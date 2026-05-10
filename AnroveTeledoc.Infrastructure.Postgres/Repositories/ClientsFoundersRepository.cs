using System.Linq.Expressions;
using AnroveTeledoc.Application.Abstractions.Database.Repositories;
using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AnroveTeledoc.Infrastructure.Postgres.Repositories;

public sealed class ClientsFoundersRepository(
    AndoveTeledocDbContext context,
    ILogger<ClientsFoundersRepository> logger) : IClientFoundersRepository
{
    public async Task<UnitResult<Error>> Add(ClientFounder clientFounder, CancellationToken ct = default)
    {
        try
        {
            await context.ClientsFounders.AddAsync(clientFounder, ct);
            return UnitResult.Success<Error>();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while add client founder");
            return UnitResult.Failure(GeneralErrors.DatabaseError("Error while add client founder"));
        }
    }

    public async Task<Result<ClientFounder, Error>> GetBy(
        Expression<Func<ClientFounder, bool>> predicate,
        CancellationToken ct = default)
    {
        try
        {
            ClientFounder? clientFounder = await context.ClientsFounders.FirstOrDefaultAsync(predicate, ct);
            return clientFounder is null ? GeneralErrors.NotFound(null, "client founder") : clientFounder;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while get client founder");
            return GeneralErrors.DatabaseError("Error while get client founder");
        }
    }

    public UnitResult<Error> Delete(ClientFounder clientFounder, CancellationToken ct = default)
    {
        try
        {
            context.ClientsFounders.Remove(clientFounder);
            return UnitResult.Success<Error>();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while delete client founder");
            return UnitResult.Failure(GeneralErrors.DatabaseError("Error while delete client founder"));
        }
    }
}
