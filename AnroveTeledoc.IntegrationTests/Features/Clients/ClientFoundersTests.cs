using System.Net;
using AnroveTeledoc.Domain.Models.Enums;
using AnroveTeledoc.Infrastructure.Postgres;
using AnroveTeledoc.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AnroveTeledoc.IntegrationTests.Features.Clients;

[Collection(IntegrationTestSuite.Name)]
public sealed class ClientFoundersTests(IntegrationTestsWebFactory factory)
    : IntegrationTestBase(factory)
{
    [Fact]
    public async Task AddFounderToClient_ShouldPersistRelation()
    {
        Guid clientId = await CreateClientAsync(title: "OOO Alpha", inn: "7707083893");
        Guid founderId = await CreateFounderAsync(inn: "500100732259");

        HttpResponseMessage response = await HttpClient.PostAsync(
            new Uri($"/clients/{clientId}/founders/{founderId}", UriKind.Relative),
            content: null);

        response.EnsureSuccessStatusCode();

        bool relationExists = await ExecuteInScopeAsync(async sp =>
        {
            AndoveTeledocDbContext dbContext = sp.GetRequiredService<AndoveTeledocDbContext>();

            return await dbContext.ClientsFounders.AnyAsync(x =>
                x.ClientId == clientId && x.FounderId == founderId);
        });

        Assert.True(relationExists);
    }

    [Fact]
    public async Task AddFounderToIndividualClient_ShouldReturnConflict()
    {
        Guid clientId = await CreateClientAsync(
            title: "IP Petrov",
            inn: "772816897110",
            type: ClientType.IP);
        Guid founderId = await CreateFounderAsync(inn: "500100732259");

        HttpResponseMessage response = await HttpClient.PostAsync(
            new Uri($"/clients/{clientId}/founders/{founderId}", UriKind.Relative),
            content: null);

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.Conflict);

        Assert.Equal("CONFLICT", error.Type);
        Assert.Contains(error.Messages, message =>
            message.Code == "client.founders.not.allowed" && message.InvalidField == "clientType");
    }

    [Fact]
    public async Task AddFounderToClient_WhenRelationAlreadyExists_ShouldReturnConflict()
    {
        Guid clientId = await CreateClientAsync(title: "OOO Alpha", inn: "7707083893");
        Guid founderId = await CreateFounderAsync(inn: "500100732259");
        await AddFounderToClientAsync(clientId, founderId);

        HttpResponseMessage response = await HttpClient.PostAsync(
            new Uri($"/clients/{clientId}/founders/{founderId}", UriKind.Relative),
            content: null);

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.Conflict);

        Assert.Equal("CONFLICT", error.Type);
        Assert.Contains(error.Messages, message =>
            message.Code == "client.founder.already.added" && message.InvalidField == "founderId");
    }

    [Fact]
    public async Task RemoveFounderFromClient_ShouldRemoveRelation()
    {
        Guid clientId = await CreateClientAsync(title: "OOO Alpha", inn: "7707083893");
        Guid founderId = await CreateFounderAsync(inn: "500100732259");
        await AddFounderToClientAsync(clientId, founderId);

        HttpResponseMessage response = await HttpClient.DeleteAsync(
            new Uri($"/clients/{clientId}/founders/{founderId}", UriKind.Relative));

        response.EnsureSuccessStatusCode();

        bool relationExists = await ExecuteInScopeAsync(async sp =>
        {
            AndoveTeledocDbContext dbContext = sp.GetRequiredService<AndoveTeledocDbContext>();

            return await dbContext.ClientsFounders.AnyAsync(x =>
                x.ClientId == clientId && x.FounderId == founderId);
        });

        Assert.False(relationExists);
    }

    [Fact]
    public async Task RemoveFounderFromClient_WhenRelationDoesNotExist_ShouldReturnNotFound()
    {
        Guid clientId = await CreateClientAsync(title: "OOO Alpha", inn: "7707083893");
        Guid founderId = await CreateFounderAsync(inn: "500100732259");

        HttpResponseMessage response = await HttpClient.DeleteAsync(
            new Uri($"/clients/{clientId}/founders/{founderId}", UriKind.Relative));

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.NotFound);

        Assert.Equal("NOT_FOUND", error.Type);
        Assert.Contains(error.Messages, message => message.Code == "client.founder.not.found");
    }
}
