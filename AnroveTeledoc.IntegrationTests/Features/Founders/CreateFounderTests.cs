using System.Net;
using AnroveTeledoc.Application.Features.Founders;
using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Infrastructure.Postgres;
using AnroveTeledoc.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AnroveTeledoc.IntegrationTests.Features.Founders;

[Collection(IntegrationTestSuite.Name)]
public sealed class CreateFounderTests(IntegrationTestsWebFactory factory)
    : IntegrationTestBase(factory)
{
    [Fact]
    public async Task CreateFounder_ShouldPersistFounder()
    {
        var command = new CreateFounderCommand(
            FirstName: "Ivan",
            LastName: "Ivanov",
            Patronymic: "Ivanovich",
            Inn: "500100732259");

        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("/founders", command);

        Guid founderId = await response.ReadResultAsync<Guid>();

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
    public async Task CreateFounder_WithoutLastName_ShouldReturnBadRequest()
    {
        var command = new CreateFounderCommand(
            FirstName: "Ivan",
            LastName: string.Empty,
            Patronymic: null,
            Inn: "500100732259");

        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("/founders", command);

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.BadRequest);

        Assert.Equal("VALIDATION", error.Type);
        Assert.Contains(error.Messages, message => message.Code == "length.is.invalid");
    }

    [Fact]
    public async Task CreateFounder_WithDuplicateInn_ShouldReturnConflict()
    {
        await CreateFounderAsync(firstName: "Ivan", lastName: "Ivanov", inn: "500100732259");

        var command = new CreateFounderCommand(
            FirstName: "Petr",
            LastName: "Petrov",
            Patronymic: null,
            Inn: "500100732259");

        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("/founders", command);

        ErrorResponse error = await response.ReadErrorAsync(HttpStatusCode.Conflict);

        Assert.Equal("CONFLICT", error.Type);
        Assert.Contains(error.Messages, message =>
            message.Code == "founder.inn.already.exists" && message.InvalidField == "inn");
    }
}
