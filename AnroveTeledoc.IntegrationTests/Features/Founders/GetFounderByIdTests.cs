using System.Net;
using AnroveTeledoc.Contracts;
using AnroveTeledoc.IntegrationTests.Infrastructure;

namespace AnroveTeledoc.IntegrationTests.Features.Founders;

[Collection(IntegrationTestSuite.Name)]
public sealed class GetFounderByIdTests(IntegrationTestsWebFactory factory)
    : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GetFounderById_ShouldReturnFounder()
    {
        Guid founderId = await CreateFounderAsync(
            firstName: "Ivan",
            lastName: "Ivanov",
            patronymic: "Ivanovich",
            inn: "500100732259");

        HttpResponseMessage response = await HttpClient.GetAsync(new Uri($"/founders/{founderId}", UriKind.Relative));

        FounderDto founder = await response.ReadResultAsync<FounderDto>();

        Assert.Equal(founderId, founder.Id);
        Assert.Equal("Ivan", founder.FirstName);
        Assert.Equal("Ivanov", founder.LastName);
        Assert.Equal("Ivanovich", founder.Patronymic);
        Assert.Equal("500100732259", founder.Inn);
    }

    [Fact]
    public async Task GetFounderById_WhenFounderDoesNotExist_ShouldReturnNotFound()
    {
        Guid founderId = Guid.CreateVersion7();

        HttpResponseMessage response = await HttpClient.GetAsync(new Uri($"/founders/{founderId}", UriKind.Relative));

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.NotFound);

        Assert.Equal("NOT_FOUND", error.Type);
        Assert.Contains(error.Messages, message =>
            message.Code == "founder.not.found" && message.InvalidField == "founderId");
    }
}
