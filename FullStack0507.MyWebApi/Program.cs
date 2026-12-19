using Asp.Versioning;
using FullStack0507.MyInfrastructure;
using Microsoft.EntityFrameworkCore;
using FullStack0507.MyApplication;
using FullStack0507.MySharedPresentation.Extensions;
using FullStack0507.MySharedPresentation.Middlewares;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

//Serilog: console + rolling file sinks, configured in appsettings.json ("Serilog" section).
//Registered first so startup errors are logged as well.
builder.AddMySerilog();

string connectionString = builder.Configuration.GetConnectionString("AppDbContext") ??
    throw new InvalidOperationException("Connection string 'AppDbContext' not found.");

//Read-only data source for reporting / query-only paths. Optional: it falls back to the
//write connection string when only "AppDbContext" is configured.
string readonlyConnectionString = builder.Configuration.GetConnectionString("AppDbContextReadonly") ?? connectionString;

builder.AddServiceDefaults();
// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services
    .AddMyCors(MyAllowSpecificOrigins)
    .AddMyVersion()
    .AddMyApplicaion()
    .AddMyInfrastructure(connectionString, readonlyConnectionString);

var app = builder.Build();

//Applies the pending migrations at startup so a fresh database (e.g. the SQL Server
//container of docker compose) is created and up to date before the first request.
//Disable it with "Database:MigrateOnStartup=false" when another process owns the schema.
if (app.Configuration.GetValue("Database:MigrateOnStartup", true))
{
    await app.Services.ApplyMigrationsWithRetryAsync(app.Logger);
}

app.MapDefaultEndpoints();

//Global exception handler: keep it first so it wraps every other middleware.
app.UseMyExceptionHandler();

//One summary log line per HTTP request (method, path, status, elapsed ms).
//The exception itself is already logged by UseMyExceptionHandler, so keep the
//request log line free of the stack trace to avoid writing it twice.
app.UseSerilogRequestLogging(options =>
{
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
        diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
    };
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//Swagger is served in every environment: the docker compose stack runs as "Production"
//by default, and without it the API could not be explored at all from the container.
app.UseSwagger();
app.UseSwaggerUI();

app.MapHealthChecks("/healthz");

app.UseHttpsRedirection();

app.UseCors(MyAllowSpecificOrigins);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

try
{
    Log.Information("Starting {ApplicationName} on {Environment}.",
        builder.Environment.ApplicationName, builder.Environment.EnvironmentName);

    app.Run();
}
catch (Exception exception)
{
    Log.Fatal(exception, "{ApplicationName} terminated unexpectedly.", builder.Environment.ApplicationName);
}
finally
{
    //Flushes and disposes the file sink, so the last events are not lost.
    await Log.CloseAndFlushAsync();
}
