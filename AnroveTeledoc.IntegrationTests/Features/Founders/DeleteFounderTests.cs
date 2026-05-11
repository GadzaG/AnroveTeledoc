using System.Net;
using AnroveTeledoc.Infrastructure.Postgres;
using AnroveTeledoc.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AnroveTeledoc.IntegrationTests.Features.Founders;

[Collection(IntegrationTestSuite.Name)]
public sealed class DeleteFounderTests(IntegrationTestsWebFactory factory)
    : IntegrationTestBase(factory)
{
    [Fact]
    public async Task DeleteFounder_ShouldRemoveFounder()
    {
        Guid founderId = await CreateFounderAsync();

        HttpResponseMessage response = await HttpClient.DeleteAsync(new Uri($"/founders/{founderId}", UriKind.Relative));

        response.EnsureSuccessStatusCode();

        bool founderExists = await ExecuteInScopeAsync(async sp =>
        {
            AndoveTeledocDbContext dbContext = sp.GetRequiredService<AndoveTeledocDbContext>();

            return await dbContext.Founders.AnyAsync(x => x.Id == founderId);
        });

        Assert.False(founderExists);
    }

    [Fact]
    public async Task DeleteFounder_WhenFounderDoesNotExist_ShouldReturnNotFound()
    {
        Guid founderId = Guid.CreateVersion7();

        HttpResponseMessage response = await HttpClient.DeleteAsync(new Uri($"/founders/{founderId}", UriKind.Relative));

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.NotFound);

        Assert.Equal("NOT_FOUND", error.Type);
        Assert.Contains(error.Messages, message =>
            message is { Code: "founder.not.found", InvalidField: "founderId" });
    }
}
