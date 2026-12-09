using FluentValidation;
using FluentValidation.Results;
using FullStack0507.MySharedApplication.Wrappers;
using MediatR;
using System.Net;

namespace FullStack0507.MyApplication.Behaviours;

/// <summary>
/// MediatR pipeline behaviour: runs every <see cref="IValidator{T}"/> registered for the request
/// before its handler, and answers a <see cref="Result"/> failure (400) instead of throwing,
/// so the validators stay in the Application layer and the controllers only see Results.
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next(cancellationToken);

        ValidationContext<TRequest> context = new(request);
        ValidationResult[] results = await Task.WhenAll(
            _validators.Select(validator => validator.ValidateAsync(context, cancellationToken)));

        ValidationFailure[] failures = results
            .SelectMany(result => result.Errors)
            .ToArray();

        if (failures.Length == 0)
            return await next(cancellationToken);

        Error validationError = new("Error.Validation", string.Join(" | ", failures.Select(failure => failure.ErrorMessage)));

        //Only handlers that answer a Result can report the failure without an exception.
        if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
        {
            Type dataType = typeof(TResponse).GetGenericArguments()[0];
            object failureResult = typeof(Result)
                .GetMethod(nameof(Result.Failure), 1, [typeof(Error), typeof(HttpStatusCode), typeof(string)])!
                .MakeGenericMethod(dataType)
                .Invoke(null, [validationError, HttpStatusCode.BadRequest, null])!;

            return (TResponse)failureResult;
        }

        throw new ValidationException(results.SelectMany(result => result.Errors));
    }
}