using AnroveTeledoc.Application.Abstractions.Cache;
using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace AnroveTeledoc.Infrastructure.Redis;

public sealed class HybridAppCache(
    HybridCache cache,
    ILogger<HybridAppCache> logger) : ICache
{
    public async Task<Result<T, Error>> GetAsync<T>(string key, CancellationToken ct = default)
    {
        try
        {
            T? value = await cache.GetOrCreateAsync(
                key,
                _ => ValueTask.FromResult<T?>(default),
                cancellationToken: ct);

            if (value is null)
            {
                return GeneralErrors.NotFound(null, "cache");
            }

            return value;
        }
        catch (OperationCanceledException)
        {
            return GeneralErrors.OperationCancelled();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to get cache value by key {CacheKey}", key);
            return GeneralErrors.DatabaseError("Error while reading cache");
        }
    }

    public async Task<UnitResult<Error>> SetAsync<T>(
        string key,
        T value,
        TimeSpan ttl,
        TimeSpan? localTtl = null,
        CancellationToken ct = default)
    {
        try
        {
            await cache.SetAsync(
                key,
                value,
                new HybridCacheEntryOptions
                {
                    Expiration = ttl,
                    LocalCacheExpiration = localTtl
                },
                cancellationToken: ct);

            return UnitResult.Success<Error>();
        }
        catch (OperationCanceledException)
        {
            return GeneralErrors.OperationCancelled();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to set cache value by key {CacheKey}", key);
            return GeneralErrors.DatabaseError("Error while writing cache");
        }
    }

    public async Task<UnitResult<Error>> RemoveAsync(string key, CancellationToken ct = default)
    {
        try
        {
            await cache.RemoveAsync(key, ct);
            return UnitResult.Success<Error>();
        }
        catch (OperationCanceledException)
        {
            return GeneralErrors.OperationCancelled();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to remove cache value by key {CacheKey}", key);
            return GeneralErrors.DatabaseError("Error while removing cache");
        }
    }

    public async Task<Result<IReadOnlyDictionary<string, T>, Error>> GetManyAsync<T>(
        IReadOnlyCollection<string> keys,
        CancellationToken ct = default)
    {
        try
        {
            IEnumerable<Task<(string Key, Result<T, Error> Cached)>> tasks = keys.Select(async k =>
            {
                Result<T, Error> cached = await GetAsync<T>(k, ct);
                return (Key: k, Cached: cached);
            });

            (string Key, Result<T, Error> Cached)[] pairs = await Task.WhenAll(tasks);

            Dictionary<string, T> dictionary = pairs
                .Where(x => x.Cached.IsSuccess)
                .ToDictionary(x => x.Key, x => x.Cached.Value);

            return dictionary;
        }
        catch (OperationCanceledException)
        {
            return GeneralErrors.OperationCancelled();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to get many cache values");
            return GeneralErrors.DatabaseError("Error while reading cache");
        }
    }
}
