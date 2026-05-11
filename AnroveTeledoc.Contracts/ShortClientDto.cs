namespace AnroveTeledoc.Contracts;

public record ShortClientDto
{
    public Guid Id { get; init; }

    public string Title { get; init; }

    public string Inn { get; init; }

    public string Type { get; init; }

    public int FoundersCount { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime UpdatedAt { get; init; }
}
