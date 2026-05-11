using System.Net;
using AnroveTeledoc.Infrastructure.Postgres;
using AnroveTeledoc.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AnroveTeledoc.IntegrationTests.Features.Clients;

[Collection(IntegrationTestSuite.Name)]
public sealed class DeleteClientTests(IntegrationTestsWebFactory factory)
    : IntegrationTestBase(factory)
{
    [Fact]
    public async Task DeleteClient_ShouldRemoveClient()
    {
        Guid clientId = await CreateClientAsync();

        HttpResponseMessage response = await HttpClient.DeleteAsync(new Uri($"/clients/{clientId}", UriKind.Relative));

        response.EnsureSuccessStatusCode();

        bool clientExists = await ExecuteInScopeAsync(async sp =>
        {
            AndoveTeledocDbContext dbContext = sp.GetRequiredService<AndoveTeledocDbContext>();

            return await dbContext.Clients.AnyAsync(x => x.Id == clientId);
        });

        Assert.False(clientExists);
    }

    [Fact]
    public async Task DeleteClient_WhenClientDoesNotExist_ShouldReturnNotFound()
    {
        Guid clientId = Guid.CreateVersion7();

        HttpResponseMessage response = await HttpClient.DeleteAsync(new Uri($"/clients/{clientId}", UriKind.Relative));

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.NotFound);

        Assert.Equal("NOT_FOUND", error.Type);
        Assert.Contains(error.Messages, message =>
            message.Code == "client.not.found" && message.InvalidField == "clientId");
    }
}
