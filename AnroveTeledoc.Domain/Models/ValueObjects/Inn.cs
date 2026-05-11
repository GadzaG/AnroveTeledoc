using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;

namespace AnroveTeledoc.Domain.Models.ValueObjects;

public record Inn
{
    public const int LEGAL_ENTITY_LENGTH = 10;

    public const int INDIVIDUAL_LENGTH = 12;

    public const int MAX_LENGTH = INDIVIDUAL_LENGTH;

    private static readonly int[] _legalEntityCoefficients = [2, 4, 10, 3, 5, 9, 4, 6, 8];

    private static readonly int[] _individualEleventhDigitCoefficients = [7, 2, 4, 10, 3, 5, 9, 4, 6, 8];

    private static readonly int[] _individualTwelfthDigitCoefficients = [3, 7, 2, 4, 10, 3, 5, 9, 4, 6, 8];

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
        if (!HasValidLength(inn))
        {
            return false;
        }

        if (!inn.All(char.IsDigit))
        {
            return false;
        }

        int[] digits = inn.Select(c => c - '0').ToArray();

        return inn.Length switch
        {
            LEGAL_ENTITY_LENGTH => IsValidLegalEntityInn(digits),
            INDIVIDUAL_LENGTH => IsValidIndividualInn(digits),
            _ => false
        };
    }

    private static bool HasValidLength(string inn) =>
        inn.Length is LEGAL_ENTITY_LENGTH or INDIVIDUAL_LENGTH;

    private static bool IsValidLegalEntityInn(int[] digits)
    {
        int controlDigit = CalculateControlDigit(digits, _legalEntityCoefficients);

        return controlDigit == digits[9];
    }

    private static bool IsValidIndividualInn(int[] digits)
    {
        int control11 = CalculateControlDigit(digits, _individualEleventhDigitCoefficients);
        int control12 = CalculateControlDigit(digits, _individualTwelfthDigitCoefficients);

        return control11 == digits[10] && control12 == digits[11];
    }

    private static int CalculateControlDigit(int[] digits, int[] coefficients)
    {
        int sum = 0;
        for (int i = 0; i < coefficients.Length; i++)
        {
            sum += digits[i] * coefficients[i];
        }

        return (sum % 11) % 10;
    }
}
