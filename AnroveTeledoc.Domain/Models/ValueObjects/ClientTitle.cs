using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;

namespace AnroveTeledoc.Domain.Models.ValueObjects;

public record ClientTitle
{
    public const int MAX_LENGTH = 128;

    public const int MAX_LENGHT = MAX_LENGTH;

    public string Value { get;  private set; }

    private ClientTitle(string value)
    {
        Value = value;
    }

    public static Result<ClientTitle, Error> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > MAX_LENGTH)
        {
            return GeneralErrors.ValueIsInvalid("title");
        }

        return new ClientTitle(value);
    }
}
