using AnroveTeledoc.Domain.Models.ValueObjects;
using AnroveTeledoc.Domain.Shared;

namespace AnroveTeledoc.UnitTests.ValueObjects;

public class FullNameTests
{
    [Fact]
    public void Create_ShouldReturnSuccessAndTrimParts_WhenFullNameIsValid()
    {
        var result = FullName.Create(" Иван ", " Иванов ", " Иванович ");

        Assert.True(result.IsSuccess);
        Assert.Equal("Иван", result.Value.FirstName);
        Assert.Equal("Иванов", result.Value.LastName);
        Assert.Equal("Иванович", result.Value.Patronymic);
    }

    [Fact]
    public void Create_ShouldReturnSuccessAndNullPatronymic_WhenPatronymicIsWhiteSpace()
    {
        var result = FullName.Create("Иван", "Иванов", " ");

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value.Patronymic);
    }

    [Theory]
    [InlineData("", "Иванов")]
    [InlineData(" ", "Иванов")]
    [InlineData("Иван", "")]
    [InlineData("Иван", " ")]
    public void Create_ShouldReturnValidationError_WhenRequiredPartsAreEmpty(
        string firstName,
        string lastName)
    {
        var result = FullName.Create(firstName, lastName);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.VALIDATION, result.Error.Type);
        Assert.Null(result.Error.Messages[0].InvalidField);
    }

    [Theory]
    [InlineData("firstName")]
    [InlineData("lastName")]
    [InlineData("patronymic")]
    public void Create_ShouldReturnValidationError_WhenPartIsTooLong(string invalidField)
    {
        string validPart = "Иван";
        string tooLongPart = new('а', FullName.MAX_PART_LENGTH + 1);

        string firstName = invalidField == "firstName" ? tooLongPart : validPart;
        string lastName = invalidField == "lastName" ? tooLongPart : validPart;
        string? patronymic = invalidField == "patronymic" ? tooLongPart : null;

        var result = FullName.Create(firstName, lastName, patronymic);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.VALIDATION, result.Error.Type);
        Assert.Equal(invalidField, result.Error.Messages[0].InvalidField);
    }
}
