using AnroveTeledoc.Domain.Models.ValueObjects;
using AnroveTeledoc.Domain.Shared;
using CSharpFunctionalExtensions;

namespace AnroveTeledoc.UnitTests.ValueObjects;

public class InnTests
{
    [Theory]
    [InlineData("7707083893")]
    [InlineData("7830002293")]
    [InlineData("500100732259")]
    [InlineData("772816897110")]
    public void Create_ShouldReturnSuccess_WhenInnIsValid(string inn)
    {
        Result<Inn, Error> result = Inn.Create(inn);

        Assert.True(result.IsSuccess);
        Assert.Equal(inn, result.Value.Value);
    }

    [Fact]
    public void Create_ShouldTrimInn_WhenInnHasOuterWhiteSpace()
    {
        var result = Inn.Create(" 7707083893 ");

        Assert.True(result.IsSuccess);
        Assert.Equal("7707083893", result.Value.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_ShouldReturnValidationError_WhenInnIsEmpty(string inn)
    {
        var result = Inn.Create(inn);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.VALIDATION, result.Error.Type);
        Assert.Null(result.Error.Messages[0].InvalidField);
    }

    [Theory]
    [InlineData("7707083890")]
    [InlineData("500100732250")]
    [InlineData("123")]
    [InlineData("770708389A")]
    public void Create_ShouldReturnValidationError_WhenInnIsInvalid(string inn)
    {
        var result = Inn.Create(inn);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.VALIDATION, result.Error.Type);
        Assert.Equal("inn", result.Error.Messages[0].InvalidField);
    }
}
