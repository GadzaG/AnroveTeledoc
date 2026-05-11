using System.Net;
using AnroveTeledoc.Contracts;
using AnroveTeledoc.IntegrationTests.Infrastructure;

namespace AnroveTeledoc.IntegrationTests.Features.Clients;

[Collection(IntegrationTestSuite.Name)]
public sealed class GetClientByIdTests(IntegrationTestsWebFactory factory)
    : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GetClientById_ShouldReturnClient()
    {
        Guid clientId = await CreateClientAsync(title: "OOO Alpha", inn: "7707083893");

        HttpResponseMessage response = await HttpClient.GetAsync(new Uri($"/clients/{clientId}", UriKind.Relative));

        ClientDto client = await response.ReadResultAsync<ClientDto>();

        Assert.Equal(clientId, client.Id);
        Assert.Equal("OOO Alpha", client.Title);
        Assert.Equal("7707083893", client.Inn);
    }

    [Fact]
    public async Task GetClientById_WhenClientDoesNotExist_ShouldReturnNotFound()
    {
        Guid clientId = Guid.CreateVersion7();

        HttpResponseMessage response = await HttpClient.GetAsync(new Uri($"/clients/{clientId}", UriKind.Relative));

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.NotFound);

        Assert.Equal("NOT_FOUND", error.Type);
        Assert.Contains(error.Messages, message =>
            message.Code == "client.not.found" && message.InvalidField == "clientId");
    }
}
