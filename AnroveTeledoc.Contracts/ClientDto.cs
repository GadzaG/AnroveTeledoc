namespace AnroveTeledoc.Contracts;

public record ClientDto
{
    public Guid Id { get; init; }

    public string Title { get; init; }

    public string Inn { get; init; }

}