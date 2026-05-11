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
public sealed class CreateClientTests(IntegrationTestsWebFactory factory)
    : IntegrationTestBase(factory)
{
    [Fact]
    public async Task CreateClient_ShouldPersistLegalEntityClient()
    {
        var command = new CreateClientCommand(
            Title: "OOO Romashka",
            Inn: "7707083893",
            Type: ClientType.UL);

        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("/clients", command);

        Guid clientId = await response.ReadResultAsync<Guid>();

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
    public async Task CreateClient_WithInvalidInn_ShouldReturnBadRequest()
    {
        var command = new CreateClientCommand(
            Title: "OOO Invalid",
            Inn: "123",
            Type: ClientType.UL);

        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("/clients", command);

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.BadRequest);

        Assert.Equal("VALIDATION", error.Type);
        Assert.Contains(error.Messages, message =>
            message.Code == "value.is.invalid" && message.InvalidField == "inn");
    }

    [Fact]
    public async Task CreateClient_WithDuplicateInn_ShouldReturnConflict()
    {
        await CreateClientAsync(title: "OOO First", inn: "7707083893");

        var command = new CreateClientCommand(
            Title: "OOO Second",
            Inn: "7707083893",
            Type: ClientType.UL);

        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("/clients", command);

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.Conflict);

        Assert.Equal("CONFLICT", error.Type);
        Assert.Contains(error.Messages, message =>
            message.Code == "client.inn.already.exists" && message.InvalidField == "inn");
    }
}
