using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace LibraryApplication.Behaviors;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private const int SlowThresholdMs = 500;
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger) => _logger = logger;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
                                        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var stopwatch = Stopwatch.StartNew();
        var succeeded = false;
        try
        {
            var response = await next();
            succeeded = true;
            return response;
        }
        finally
        {
            stopwatch.Stop();
            var ms = stopwatch.ElapsedMilliseconds;
            var outcome = succeeded ? "Handled" : "Failed";
            if (ms > SlowThresholdMs)
                _logger.LogWarning("Slow request {RequestName} took {ElapsedMs} ms ({Outcome})", requestName, ms, outcome);
            else
                _logger.LogInformation("{Outcome} {RequestName} in {ElapsedMs} ms", outcome, requestName, ms);
        }
    }
}