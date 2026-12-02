using System.Diagnostics;
using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Context;
using Serilog.Core.Enrichers;

namespace FullStack0507.MySharedPresentation.Middlewares;

/// <summary>
/// Global exception handler: a single safety net for every unhandled exception
/// of the request pipeline.
/// - logs the exception with Serilog (request path, method, trace id, ...)
/// - returns a RFC 7807 <see cref="ProblemDetails"/> body instead of a raw 500,
///   the same contract shape that <c>ResultExtensions.ToActionResult</c> uses
/// - never leaks stack traces / internal messages outside Development
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        //Push request data into the log scope, so every event written while
        //handling this request (including the exception) carries it.
        using (LogContext.Push(
                   new PropertyEnricher("RequestPath", context.Request.Path.Value),
                   new PropertyEnricher("RequestMethod", context.Request.Method),
                   new PropertyEnricher("TraceId", context.TraceIdentifier)))
        {
            try
            {
                await _next(context);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                //The client went away (closed the tab / cancelled the token).
                //This is not an application error, it is only worth an information log.
                _logger.LogInformation("Request {Method} {Path} was aborted by the client.",
                    context.Request.Method, context.Request.Path);

                //The response cannot be written anymore, so just stop the pipeline.
                throw;
            }
            catch (Exception exception)
            {
                await HandleExceptionAsync(context, exception);
            }
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        bool isDevelopment = _environment.IsDevelopment();

        //Fatal: an unhandled exception means the request failed unexpectedly.
        _logger.LogError(exception, "Unhandled exception while processing {Method} {Path}.",
            context.Request.Method, context.Request.Path);

        if (context.Response.HasStarted)
        {
            //Headers are already on the wire, the exception is logged but the
            //response cannot be rewritten. Re-throw so the server can abort it.
            _logger.LogWarning("The response for {Path} has already started; it will be aborted.",
                context.Request.Path);
            throw exception;
        }

        context.Response.Clear();
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var problemDetails = new ProblemDetails
        {
            Type = $"https://httpstatuses.com/{(int)HttpStatusCode.InternalServerError}",
            Title = "Error.InternalServerError",
            Detail = isDevelopment
                ? exception.Message
                : "An unexpected error occurred. Please contact support with the trace id.",
            Status = (int)HttpStatusCode.InternalServerError,
            Instance = context.Request.Path
        };

        //The trace id is the bridge between the user's report and the log file.
        problemDetails.Extensions["traceId"] = context.TraceIdentifier;

        if (isDevelopment)
        {
            problemDetails.Extensions["exception"] = exception.ToString();
            problemDetails.Extensions["stackTrace"] = new StackTrace(exception, true).ToString();
        }

        await context.Response.WriteAsJsonAsync(problemDetails, options: null, contentType: "application/problem+json",
            cancellationToken: context.RequestAborted);
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    /// <summary>
    /// Registers the global exception handler. Add it at the top of the middleware
    /// pipeline (before CORS / auth / routing) so it also covers those middlewares.
    /// </summary>
    public static IApplicationBuilder UseMyExceptionHandler(this IApplicationBuilder app) =>
        app.UseMiddleware<ExceptionHandlingMiddleware>();
}
