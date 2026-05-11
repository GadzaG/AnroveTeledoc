using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;

namespace AnroveTeledoc.Domain.Models;

public sealed class ClientFounder
{
    public Guid ClientId { get; private set; }

    public Guid FounderId { get; private set; }

    private ClientFounder()
    {
    }

    private ClientFounder(Guid clientId, Guid founderId)
    {
        ClientId = clientId;
        FounderId = founderId;
        CreatedAt = DateTime.UtcNow;
    }

    public DateTime CreatedAt { get; private set; }

    public static Result<ClientFounder, Error> Create(Guid clientId, Guid founderId)
    {
        if (clientId == Guid.Empty)
        {
            return GeneralErrors.ValueIsInvalid("clientId");
        }

        if (founderId == Guid.Empty)
        {
            return GeneralErrors.ValueIsInvalid("founderId");
        }

        return new ClientFounder(clientId, founderId);
    }
}
