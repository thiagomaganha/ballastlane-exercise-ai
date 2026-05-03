using MediatR;
using Microsoft.Extensions.Logging;

namespace TaskManagement.Application.Common.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        logger.LogInformation("Handling {RequestName}", requestName);
        var start = DateTimeOffset.UtcNow;

        var response = await next();

        var elapsed = DateTimeOffset.UtcNow - start;
        logger.LogInformation(
            "Handled {RequestName} in {ElapsedMs}ms",
            requestName,
            elapsed.TotalMilliseconds);

        return response;
    }
}
