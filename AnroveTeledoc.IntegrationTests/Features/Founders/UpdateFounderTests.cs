using System.Net;
using AnroveTeledoc.Application.Features.Founders;
using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Infrastructure.Postgres;
using AnroveTeledoc.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AnroveTeledoc.IntegrationTests.Features.Founders;

[Collection(IntegrationTestSuite.Name)]
public sealed class UpdateFounderTests(IntegrationTestsWebFactory factory)
    : IntegrationTestBase(factory)
{
    [Fact]
    public async Task UpdateFounder_ShouldPersistChanges()
    {
        Guid founderId = await CreateFounderAsync(firstName: "Ivan", lastName: "Ivanov", inn: "500100732259");
        var command = new UpdateFounderCommand(founderId, "Petr", "Petrov", null, "772816897110");

        HttpResponseMessage response = await HttpClient.PutAsJsonAsync("/founders", command);

        response.EnsureSuccessStatusCode();

        Founder founder = await ExecuteInScopeAsync(async sp =>
        {
            AndoveTeledocDbContext dbContext = sp.GetRequiredService<AndoveTeledocDbContext>();

            return await dbContext.Founders
                .AsNoTracking()
                .SingleAsync(x => x.Id == founderId);
        });

        Assert.Equal(command.FirstName, founder.FullName.FirstName);
        Assert.Equal(command.LastName, founder.FullName.LastName);
        Assert.Equal(command.Patronymic, founder.FullName.Patronymic);
        Assert.Equal(command.Inn, founder.Inn.Value);
    }

    [Fact]
    public async Task UpdateFounder_WhenFounderDoesNotExist_ShouldReturnNotFound()
    {
        var command = new UpdateFounderCommand(Guid.CreateVersion7(), "Petr", "Petrov", null, "500100732259");

        HttpResponseMessage response = await HttpClient.PutAsJsonAsync("/founders", command);

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.NotFound);

        Assert.Equal("NOT_FOUND", error.Type);
        Assert.Contains(error.Messages, message =>
            message.Code == "founder.not.found" && message.InvalidField == "founderId");
    }

    [Fact]
    public async Task UpdateFounder_WithDuplicateInn_ShouldReturnConflict()
    {
        Guid founderId = await CreateFounderAsync(firstName: "Ivan", lastName: "Ivanov", inn: "500100732259");
        await CreateFounderAsync(firstName: "Petr", lastName: "Petrov", patronymic: null, inn: "772816897110");
        var command = new UpdateFounderCommand(founderId, "Ivan", "Ivanov", null, "772816897110");

        HttpResponseMessage response = await HttpClient.PutAsJsonAsync("/founders", command);

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.Conflict);

        Assert.Equal("CONFLICT", error.Type);
        Assert.Contains(error.Messages, message =>
            message.Code == "founder.inn.already.exists" && message.InvalidField == "inn");
    }
}
