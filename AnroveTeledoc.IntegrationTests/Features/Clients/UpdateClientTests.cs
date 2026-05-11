using System.Net;
using AnroveTeledoc.Application.Features.Clients;
using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Models.Enums;
using AnroveTeledoc.Infrastructure.Postgres;
using AnroveTeledoc.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AnroveTeledoc.IntegrationTests.Features.Clients;

[Collection(IntegrationTestSuite.Name)]
public sealed class UpdateClientTests(IntegrationTestsWebFactory factory)
    : IntegrationTestBase(factory)
{
    [Fact]
    public async Task UpdateClient_ShouldPersistChanges()
    {
        Guid clientId = await CreateClientAsync(title: "OOO Old", inn: "7707083893");
        var command = new UpdateClientCommand(clientId, "OOO New", "7830002293", ClientType.UL);

        HttpResponseMessage response = await HttpClient.PutAsJsonAsync("/clients", command);

        response.EnsureSuccessStatusCode();

        Client client = await ExecuteInScopeAsync(async sp =>
        {
            AndoveTeledocDbContext dbContext = sp.GetRequiredService<AndoveTeledocDbContext>();

            return await dbContext.Clients
                .AsNoTracking()
                .SingleAsync(x => x.Id == clientId);
        });

        Assert.Equal(command.Title, client.Title.Value);
        Assert.Equal(command.Inn, client.Inn.Value);
        Assert.Equal(command.Type, client.Type);
    }

    [Fact]
    public async Task UpdateClient_WhenClientDoesNotExist_ShouldReturnNotFound()
    {
        var command = new UpdateClientCommand(Guid.CreateVersion7(), "OOO New", "7707083893", ClientType.UL);

        HttpResponseMessage response = await HttpClient.PutAsJsonAsync("/clients", command);

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.NotFound);

        Assert.Equal("NOT_FOUND", error.Type);
        Assert.Contains(error.Messages, message =>
            message.Code == "client.not.found" && message.InvalidField == "clientId");
    }

    [Fact]
    public async Task UpdateClient_WithDuplicateTitle_ShouldReturnConflict()
    {
        Guid clientId = await CreateClientAsync(title: "OOO First", inn: "7707083893");
        await CreateClientAsync(title: "OOO Second", inn: "7830002293");
        var command = new UpdateClientCommand(clientId, "OOO Second", "7707083893", ClientType.UL);

        HttpResponseMessage response = await HttpClient.PutAsJsonAsync("/clients", command);

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.Conflict);

        Assert.Equal("CONFLICT", error.Type);
        Assert.Contains(error.Messages, message =>
            message.Code == "client.title.already.exists" && message.InvalidField == "title");
    }
}
