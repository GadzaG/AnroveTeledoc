using AnroveTeledoc.Domain.Models.Enums;
using AnroveTeledoc.Domain.Models.ValueObjects;
using AnroveTeledoc.Domain.Shared;
using CSharpFunctionalExtensions;

namespace AnroveTeledoc.Domain.Models;

public sealed class Client : Entity<Guid>
{
    private Client()
    {
    }

    private Client(
        Guid id,
        ClientTitle title,
        Inn inn,
        ClientType type)
        : base(id)
    {
        Title = title;
        Inn = inn;
        Type = type;
        DateTime now = DateTime.UtcNow;
        CreatedAt = now;
        UpdatedAt = now;
    }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get;  private set; }

    public Inn Inn { get;  private set; }

    public ClientType Type { get;  private set; }

    public ClientTitle Title { get;  private set; }

    public static Result<Client, Error> Create(
        ClientTitle title,
        Inn inn,
        ClientType type)
    {
        Guid id = Guid.CreateVersion7();
        return new Client(id, title, inn, type);
    }

    public UnitResult<Error> Update(
        ClientTitle title,
        Inn inn,
        ClientType type)
    {
        Title = title;
        Inn = inn;
        Type = type;
        UpdatedAt = DateTime.UtcNow;

        return UnitResult.Success<Error>();
    }
}
