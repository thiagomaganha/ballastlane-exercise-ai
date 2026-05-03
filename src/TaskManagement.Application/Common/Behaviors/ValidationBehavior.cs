using System.Reflection;
using FluentValidation;
using MediatR;
using TaskManagement.Domain.Common;

namespace TaskManagement.Application.Common.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next()!;

        var context = new ValidationContext<TRequest>(request);
        var failures = validators
            .Select(v => v.Validate(context))
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failures.Count == 0)
            return await next()!;

        var error = string.Join("; ", failures.Select(f => f.ErrorMessage));

        var responseType = typeof(TResponse);
        if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(Result<>))
        {
            var failureMethod = responseType.GetMethod(
                "Failure",
                BindingFlags.Public | BindingFlags.Static,
                [typeof(string), typeof(ResultErrorType)]);

            if (failureMethod is not null)
                return (TResponse)failureMethod.Invoke(null, [error, ResultErrorType.Validation])!;
        }

        return await next()!;
    }
}
