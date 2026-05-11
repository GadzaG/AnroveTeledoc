using AnroveTeledoc.Web.Middleweres;

namespace AnroveTeledoc.Web.Configuration;

public static class AppExtensions
{
    public static IApplicationBuilder Configure(this WebApplication app)
    {
        app.UseExceptionMiddleware();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.MapHealthChecks("/health");
        app.MapControllers();

        return app;
    }
}
