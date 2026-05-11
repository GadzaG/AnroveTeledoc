using AnroveTeledoc.Application.Features.Clients;
using AnroveTeledoc.Application.Features.Founders;
using AnroveTeledoc.Domain.Models.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace AnroveTeledoc.IntegrationTests.Infrastructure;

public abstract class IntegrationTestBase(IntegrationTestsWebFactory factory)
    : IAsyncLifetime
{
    protected HttpClient HttpClient { get; } = factory.CreateClient();

    protected IServiceProvider Services => factory.Services;

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        HttpClient.Dispose();
        await factory.ResetDatabaseAsync();
    }

    protected async Task<Guid> CreateClientAsync(
        string title = "OOO Test",
        string inn = "7707083893",
        ClientType type = ClientType.UL)
    {
        HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            "/clients",
            new CreateClientCommand(title, inn, type));

        return await response.ReadResultAsync<Guid>();
    }

    protected async Task<Guid> CreateFounderAsync(
        string firstName = "Ivan",
        string lastName = "Ivanov",
        string? patronymic = "Ivanovich",
        string inn = "500100732259")
    {
        HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            "/founders",
            new CreateFounderCommand(firstName, lastName, patronymic, inn));

        return await response.ReadResultAsync<Guid>();
    }

    protected async Task AddFounderToClientAsync(Guid clientId, Guid founderId)
    {
        HttpResponseMessage response = await HttpClient.PostAsync(
            new Uri($"/clients/{clientId}/founders/{founderId}", UriKind.Relative),
            content: null);

        response.EnsureSuccessStatusCode();
    }

    protected async Task<T> ExecuteInScopeAsync<T>(Func<IServiceProvider, Task<T>> action)
    {
        await using AsyncServiceScope scope = Services.CreateAsyncScope();
        return await action(scope.ServiceProvider);
    }
}
