using AnroveTeledoc.Domain.Models.ValueObjects;
using AnroveTeledoc.Domain.Shared;
using CSharpFunctionalExtensions;

namespace AnroveTeledoc.Domain.Models;

public sealed class Founder : Entity<Guid>
{
    private Founder()
    {
    }

    private Founder(
        Guid id,
        FullName fullName,
        Inn inn)
        : base(id)
    {
        FullName = fullName;
        Inn = inn;
        DateTime now = DateTime.UtcNow;
        CreatedAt = now;
        UpdatedAt = now;
    }

    public Inn Inn { get;  private set; }

    public FullName FullName { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    public static Result<Founder, Error> Create(FullName fullName, Inn inn)
    {
        Guid id = Guid.CreateVersion7();
        return new Founder(id, fullName, inn);
    }

    public UnitResult<Error> Update(FullName fullName, Inn inn)
    {
        FullName = fullName;
        Inn = inn;
        UpdatedAt = DateTime.UtcNow;

        return UnitResult.Success<Error>();
    }
}
