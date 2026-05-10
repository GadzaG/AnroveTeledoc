using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;

namespace AnroveTeledoc.Domain.Models.ValueObjects;

public record Inn
{
    public const int LEGAL_ENTITY_LENGTH = 10;

    public const int INDIVIDUAL_LENGTH = 12;

    public const int MAX_LENGTH = INDIVIDUAL_LENGTH;

    public string Value { get; private set; }

    private Inn(string value) => Value = value;

    public static Result<Inn, Error> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return GeneralErrors.ValueIsRequired("inn");
        }

        value = value.Trim();

        if (!IsValid(value))
        {
            return GeneralErrors.ValueIsInvalid("inn");
        }

        return new Inn(value);
    }

    private static bool IsValid(string inn)
    {
        if (inn.Length != LEGAL_ENTITY_LENGTH && inn.Length != INDIVIDUAL_LENGTH)
            return false;

        if (!inn.All(char.IsDigit))
            return false;

        int[] digits = inn.Select(c => c - '0').ToArray();

        return inn.Length switch
        {
            LEGAL_ENTITY_LENGTH => IsValidLegalEntityInn(digits),
            INDIVIDUAL_LENGTH => IsValidIndividualInn(digits),
            _ => false
        };
    }

    private static bool IsValidLegalEntityInn(int[] digits)
    {
        int[] coefficients = { 2, 4, 10, 3, 5, 9, 4, 6, 8 };

        int controlDigit = CalculateControlDigit(digits, coefficients);

        return controlDigit == digits[9];
    }

    private static bool IsValidIndividualInn(int[] digits)
    {
        int[] coefficientsFor11ThDigit = { 7, 2, 4, 10, 3, 5, 9, 4, 6, 8 };
        int[] coefficientsFor12ThDigit = { 3, 7, 2, 4, 10, 3, 5, 9, 4, 6, 8 };

        int controlDigit11 = CalculateControlDigit(digits, coefficientsFor11ThDigit);
        int controlDigit12 = CalculateControlDigit(digits, coefficientsFor12ThDigit);

        return controlDigit11 == digits[10]
            && controlDigit12 == digits[11];
    }

    private static int CalculateControlDigit(int[] digits, int[] coefficients)
    {
        int sum = coefficients.Select((t, i) => digits[i] * t).Sum();

        return (sum % 11) % 10;
    }
}
