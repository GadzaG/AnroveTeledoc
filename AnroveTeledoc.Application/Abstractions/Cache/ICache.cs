using AnroveTeledoc.Domain.Shared;
using CSharpFunctionalExtensions;

namespace AnroveTeledoc.Application.Abstractions.Cache;

public interface ICache
{
    Task<Result<T, Error>> GetAsync<T>(string key, CancellationToken ct = default);

    Task<UnitResult<Error>> SetAsync<T>(
        string key,
        T value,
        TimeSpan ttl,
        TimeSpan? localTtl = null,
        CancellationToken ct = default);

    Task<UnitResult<Error>> RemoveAsync(string key, CancellationToken ct = default);

    Task<Result<IReadOnlyDictionary<string, T>, Error>> GetManyAsync<T>(
        IReadOnlyCollection<string> keys,
        CancellationToken ct = default);
}
