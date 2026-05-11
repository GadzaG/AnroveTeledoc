using AnroveTeledoc.Domain.Models.ValueObjects;
using AnroveTeledoc.Domain.Shared;
using CSharpFunctionalExtensions;

namespace AnroveTeledoc.UnitTests.ValueObjects;

public class ClientTitleTests
{
    [Fact]
    public void Create_ShouldReturnSuccess_WhenTitleIsValid()
    {
        const string title = "ООО Ромашка";

        Result<ClientTitle, Error> result = ClientTitle.Create(title);

        Assert.True(result.IsSuccess);
        Assert.Equal(title, result.Value.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_ShouldReturnValidationError_WhenTitleIsEmpty(string title)
    {
        Result<ClientTitle, Error> result = ClientTitle.Create(title);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.VALIDATION, result.Error.Type);
        Assert.Equal("title", result.Error.Messages[0].InvalidField);
    }

    [Fact]
    public void Create_ShouldReturnValidationError_WhenTitleIsTooLong()
    {
        string title = new('a', ClientTitle.MAX_LENGTH + 1);

        var result = ClientTitle.Create(title);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.VALIDATION, result.Error.Type);
        Assert.Equal("title", result.Error.Messages[0].InvalidField);
    }
}
