using System.Text.Json.Serialization;
using AnroveTeledoc.Application;
using AnroveTeledoc.Infrastructure.Postgres;
using AnroveTeledoc.Infrastructure.Redis;

namespace AnroveTeledoc.Web.Configuration;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            foreach (string xmlDocumentPath in Directory.EnumerateFiles(AppContext.BaseDirectory, "*.xml"))
            {
                options.IncludeXmlComments(xmlDocumentPath, includeControllerXmlComments: true);
            }
        });

        services.AddApplication();
        services.AddPostgres(configuration);
        services.AddRedis(configuration);
        services.AddHealthChecks();

        services.AddRouting(options =>
        {
            options.LowercaseUrls = true;
        });

        return services;
    }
}
