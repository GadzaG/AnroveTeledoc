using AnroveTeledoc.Application.Abstractions.Cache;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AnroveTeledoc.Infrastructure.Redis;

public static class DependencyInjectionRedisExtensions
{
    public const string REDIS = "Redis";

    public static IServiceCollection AddRedis(this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString(REDIS);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            connectionString = "redis:6379";
        }

        services.AddStackExchangeRedisCache(setup =>
        {
            setup.Configuration = connectionString;
        });

        services.AddHybridCache(options =>
        {
            options.DefaultEntryOptions = new HybridCacheEntryOptions
            {
                LocalCacheExpiration = TimeSpan.FromMinutes(5),
                Expiration = TimeSpan.FromMinutes(30)
            };
        });

        services.AddScoped<ICache, HybridAppCache>();

        return services;
    }
}