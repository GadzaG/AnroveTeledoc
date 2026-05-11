using System.Transactions;
using AnroveTeledoc.Application.Abstractions.Database;
using AnroveTeledoc.Application.Abstractions.Database.Repositories;
using AnroveTeledoc.Infrastructure.Postgres.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AnroveTeledoc.Infrastructure.Postgres;

public static class DependencyInjectionPostgresExtensions
{
    private const string DATABASE = "Database";
    public static IServiceCollection AddPostgres(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IClientsRepository, ClientsRepository>();
        services.AddScoped<IFoundersRepository, FoundersRepository>();
        services.AddScoped<IClientFoundersRepository, ClientsFoundersRepository>();

        services.AddDbContextPool<AndoveTeledocDbContext>((sp, options) =>
        {
            string? connectionString = configuration.GetConnectionString(DATABASE);
            IHostEnvironment hostEnvironment = sp.GetRequiredService<IHostEnvironment>();
            ILoggerFactory loggerFactory = sp.GetRequiredService<ILoggerFactory>();

            options.UseNpgsql(connectionString);

            if (hostEnvironment.IsDevelopment())
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            }

            options.UseLoggerFactory(loggerFactory);
        });

        services.AddDbContextPool<IReadDbContext, AndoveTeledocDbContext>((sp, options) =>
        {
            string? connectionString = configuration.GetConnectionString(DATABASE);
            IHostEnvironment hostEnvironment = sp.GetRequiredService<IHostEnvironment>();
            ILoggerFactory loggerFactory = sp.GetRequiredService<ILoggerFactory>();

            options.UseNpgsql(connectionString);

            if (hostEnvironment.IsDevelopment())
            {
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
            }

            options.UseLoggerFactory(loggerFactory);
        });

        services.AddScoped<ITransactionManager, TransactionManager>();
        return services;
    }
}