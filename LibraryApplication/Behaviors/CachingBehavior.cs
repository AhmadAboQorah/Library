using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace LibraryApplication.Behaviors;

public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICacheableQuery   // يعمل فقط على الطلبات اللي بتطبّق الـ Interface
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<CachingBehavior<TRequest, TResponse>> _logger;

    public CachingBehavior(IDistributedCache cache, ILogger<CachingBehavior<TRequest, TResponse>> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var key = request.CacheKey;

        try
        {
            var bytes = await _cache.GetAsync(key, cancellationToken);
            if (bytes is not null)
            {
                var cached = JsonSerializer.Deserialize<TResponse>(bytes);
                if (cached is not null)
                {
                    _logger.LogInformation("Cache HIT {Key}", key);
                    return cached;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache read failed for {Key}; falling back to database", key);
        }

        _logger.LogInformation("Cache MISS {Key}", key);
        var response = await next();

        try
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = request.CacheDuration ?? TimeSpan.FromMinutes(5)
            };
            await _cache.SetAsync(key, JsonSerializer.SerializeToUtf8Bytes(response), options, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cache write failed for {Key}", key);
        }

        return response;
    }
}