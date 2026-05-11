using System.Linq.Expressions;
using AnroveTeledoc.Application.Abstractions.Database.Repositories;
using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AnroveTeledoc.Infrastructure.Postgres.Repositories;

public sealed class ClientsRepository(
    AndoveTeledocDbContext context,
    ILogger<ClientsRepository> logger) : IClientsRepository
{
    public async Task<Result<Guid, Error>> Add(Client client, CancellationToken ct = default)
    {
        try
        {
            await context.Clients.AddAsync(client, ct);
            return client.Id;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while add client");
            return GeneralErrors.DatabaseError("Error while add client");
        }
    }

    public async Task<Result<Client, Error>> GetBy(
        Expression<Func<Client, bool>> predicate,
        CancellationToken ct = default)
    {
        try
        {
            Client? client = await context.Clients.FirstOrDefaultAsync(predicate, ct);
            return client is null ? GeneralErrors.NotFound(null, "client") : client;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while get client");
            return GeneralErrors.DatabaseError("Error while get client");
        }
    }

    public UnitResult<Error> Delete(Client client)
    {
        try
        {
            context.Clients.Remove(client);
            return UnitResult.Success<Error>();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while delete client");
            return UnitResult.Failure(GeneralErrors.DatabaseError("Error while delete client"));
        }
    }
}
