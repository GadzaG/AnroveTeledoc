using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;

namespace AnroveTeledoc.Domain.Models.ValueObjects;

public record FullName
{
    public const int MAX_PART_LENGTH = 64;

    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public string? Patronymic { get; private set; }

    private FullName(string firstName, string lastName, string? patronymic = null)
    {
        FirstName = firstName;
        LastName = lastName;
        Patronymic = patronymic;
    }

    public static Result<FullName, Error> Create(string firstName, string lastName, string? patronymic = null)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            return GeneralErrors.ValueIsRequired("firstName");
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            return GeneralErrors.ValueIsRequired("lastName");
        }

        firstName = firstName.Trim();
        lastName = lastName.Trim();
        patronymic = string.IsNullOrWhiteSpace(patronymic) ? null : patronymic.Trim();

        if (firstName.Length > MAX_PART_LENGTH)
        {
            return GeneralErrors.ValueIsInvalid("firstName");
        }

        if (lastName.Length > MAX_PART_LENGTH)
        {
            return GeneralErrors.ValueIsInvalid("lastName");
        }

        if (patronymic?.Length > MAX_PART_LENGTH)
        {
            return GeneralErrors.ValueIsInvalid("patronymic");
        }

        return new FullName(firstName, lastName, patronymic);
    }
}
