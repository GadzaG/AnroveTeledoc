using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Models.Enums;
using AnroveTeledoc.Domain.Models.ValueObjects;
using AnroveTeledoc.Domain.Shared;
using CSharpFunctionalExtensions;

namespace AnroveTeledoc.UnitTests.Models;

public class ClientTests
{
    [Fact]
    public void Create_ShouldReturnSuccess_WhenLegalEntityHasLegalEntityInn()
    {
        ClientTitle title = ClientTitle.Create("ООО Ромашка").Value;
        Inn inn = Inn.Create("7707083893").Value;

        Result<Client, Error> result = Client.Create(title, inn, ClientType.UL);

        Assert.True(result.IsSuccess);
        Assert.Equal(ClientType.UL, result.Value.Type);
        Assert.Equal(inn, result.Value.Inn);
    }

    [Fact]
    public void Create_ShouldReturnSuccess_WhenIndividualEntrepreneurHasIndividualInn()
    {
        ClientTitle title = ClientTitle.Create("ИП Иванов").Value;
        Inn inn = Inn.Create("500100732259").Value;

        Result<Client, Error> result = Client.Create(title, inn, ClientType.IP);

        Assert.True(result.IsSuccess);
        Assert.Equal(ClientType.IP, result.Value.Type);
        Assert.Equal(inn, result.Value.Inn);
    }

    [Fact]
    public void Create_ShouldReturnValidationError_WhenLegalEntityHasIndividualInn()
    {
        ClientTitle title = ClientTitle.Create("ООО Ромашка").Value;
        Inn inn = Inn.Create("500100732259").Value;

        Result<Client, Error> result = Client.Create(title, inn, ClientType.UL);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.VALIDATION, result.Error.Type);
        Assert.Equal("inn", result.Error.Messages[0].InvalidField);
    }

    [Fact]
    public void Create_ShouldReturnValidationError_WhenIndividualEntrepreneurHasLegalEntityInn()
    {
        ClientTitle title = ClientTitle.Create("ИП Иванов").Value;
        Inn inn = Inn.Create("7707083893").Value;

        Result<Client, Error> result = Client.Create(title, inn, ClientType.IP);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.VALIDATION, result.Error.Type);
        Assert.Equal("inn", result.Error.Messages[0].InvalidField);
    }

    [Fact]
    public void Update_ShouldReturnValidationError_WhenInnDoesNotMatchClientType()
    {
        ClientTitle title = ClientTitle.Create("ООО Ромашка").Value;
        Inn legalEntityInn = Inn.Create("7707083893").Value;
        Client client = Client.Create(title, legalEntityInn, ClientType.UL).Value;
        Inn individualInn = Inn.Create("500100732259").Value;

        UnitResult<Error> result = client.Update(title, individualInn, ClientType.UL);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.VALIDATION, result.Error.Type);
        Assert.Equal("inn", result.Error.Messages[0].InvalidField);
    }
}
