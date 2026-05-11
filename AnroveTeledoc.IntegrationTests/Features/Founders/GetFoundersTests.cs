using System.Net;
using AnroveTeledoc.Application.Abstractions;
using AnroveTeledoc.Contracts;
using AnroveTeledoc.IntegrationTests.Infrastructure;

namespace AnroveTeledoc.IntegrationTests.Features.Founders;

[Collection(IntegrationTestSuite.Name)]
public sealed class GetFoundersTests(IntegrationTestsWebFactory factory)
    : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GetFounders_ShouldReturnPagedFounders()
    {
        Guid founderId = await CreateFounderAsync(
            firstName: "Ivan",
            lastName: "Ivanov",
            patronymic: "Ivanovich",
            inn: "500100732259");
        await CreateFounderAsync(firstName: "Petr", lastName: "Petrov", patronymic: null, inn: "772816897110");

        HttpResponseMessage response = await HttpClient.GetAsync(
            new Uri("/founders?page=1&pageSize=10&orderBy=LAST_NAME&descending=false&search=Ivan", UriKind.Relative));

        PagedResult<ShortFounderDto> result = await response.ReadResultAsync<PagedResult<ShortFounderDto>>();

        ShortFounderDto founder = Assert.Single(result.Items);
        Assert.Equal(founderId, founder.Id);
        Assert.Equal("Ivan", founder.FirstName);
        Assert.Equal("Ivanov", founder.LastName);
        Assert.Equal("Ivanovich", founder.Patronymic);
        Assert.Equal("500100732259", founder.Inn);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task GetFounders_ByClientId_ShouldReturnLinkedFounders()
    {
        Guid clientId = await CreateClientAsync(title: "OOO Alpha", inn: "7707083893");
        Guid linkedFounderId = await CreateFounderAsync(inn: "500100732259");
        await CreateFounderAsync(firstName: "Petr", lastName: "Petrov", patronymic: null, inn: "772816897110");
        await AddFounderToClientAsync(clientId, linkedFounderId);

        HttpResponseMessage response = await HttpClient.GetAsync(
            new Uri($"/founders?page=1&pageSize=10&orderBy=CREATED_AT&clientId={clientId}", UriKind.Relative));

        PagedResult<ShortFounderDto> result = await response.ReadResultAsync<PagedResult<ShortFounderDto>>();

        ShortFounderDto founder = Assert.Single(result.Items);
        Assert.Equal(linkedFounderId, founder.Id);
    }

    [Fact]
    public async Task GetFounders_WithInvalidPageSize_ShouldReturnBadRequest()
    {
        HttpResponseMessage response = await HttpClient.GetAsync(
            new Uri("/founders?page=1&pageSize=101&orderBy=CREATED_AT", UriKind.Relative));

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.BadRequest);

        Assert.Equal("VALIDATION", error.Type);
        Assert.Contains(error.Messages, message =>
            message is { Code: "value.is.invalid", InvalidField: "pageSize" });
    }
}
