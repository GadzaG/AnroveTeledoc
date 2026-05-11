namespace AnroveTeledoc.Contracts;

public record ShortFounderDto
{
    public Guid Id { get; init; }

    public string FirstName { get; init; }

    public string LastName { get; init; }

    public string? Patronymic { get; init; }

    public string Inn { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime UpdatedAt { get; init; }
}
