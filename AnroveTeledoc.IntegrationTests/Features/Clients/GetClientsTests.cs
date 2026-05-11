using System.Net;
using AnroveTeledoc.Application.Abstractions;
using AnroveTeledoc.Contracts;
using AnroveTeledoc.Domain.Models.Enums;
using AnroveTeledoc.IntegrationTests.Infrastructure;

namespace AnroveTeledoc.IntegrationTests.Features.Clients;

[Collection(IntegrationTestSuite.Name)]
public sealed class GetClientsTests(IntegrationTestsWebFactory factory)
    : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GetClients_ShouldReturnPagedClients()
    {
        Guid clientId = await CreateClientAsync(title: "OOO Alpha", inn: "7707083893");
        Guid founderId = await CreateFounderAsync(inn: "500100732259");
        await AddFounderToClientAsync(clientId, founderId);
        await CreateClientAsync(title: "IP Petrov", inn: "772816897110", type: ClientType.IP);

        HttpResponseMessage response = await HttpClient.GetAsync(
            new Uri("/clients?page=1&pageSize=10&orderBy=TITLE&descending=false&search=OOO", UriKind.Relative));

        PagedResult<ShortClientDto> result = await response.ReadResultAsync<PagedResult<ShortClientDto>>();

        ShortClientDto client = Assert.Single(result.Items);
        Assert.Equal(clientId, client.Id);
        Assert.Equal("OOO Alpha", client.Title);
        Assert.Equal("7707083893", client.Inn);
        Assert.Equal("UL", client.Type);
        Assert.Equal(1, client.FoundersCount);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task GetClients_WithInvalidPage_ShouldReturnBadRequest()
    {
        HttpResponseMessage response = await HttpClient.GetAsync(
            new Uri("/clients?page=0&pageSize=10&orderBy=CREATED_AT", UriKind.Relative));

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.BadRequest);

        Assert.Equal("VALIDATION", error.Type);
        Assert.Contains(error.Messages, message =>
            message.Code == "value.is.invalid" && message.InvalidField == "page");
    }
}
