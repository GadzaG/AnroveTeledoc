using System.Linq.Expressions;
using AnroveTeledoc.Application.Abstractions.Database.Repositories;
using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Shared;
using AnroveTeledoc.Domain.Shared.Errors;
using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AnroveTeledoc.Infrastructure.Postgres.Repositories;

public sealed class FoundersRepository(
    AndoveTeledocDbContext context,
    ILogger<FoundersRepository> logger) : IFoundersRepository
{
    public async Task<Result<Guid, Error>> Add(Founder founder, CancellationToken ct = default)
    {
        try
        {
            await context.Founders.AddAsync(founder, ct);
            return founder.Id;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while add founder");
            return GeneralErrors.DatabaseError("Error while add founder");
        }
    }

    public async Task<Result<Founder, Error>> GetBy(
        Expression<Func<Founder, bool>> predicate,
        CancellationToken ct = default)
    {
        try
        {
            Founder? founder = await context.Founders.FirstOrDefaultAsync(predicate, ct);
            return founder is null ? GeneralErrors.NotFound(null, "founder") : founder;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while get founder");
            return GeneralErrors.DatabaseError("Error while get founder");
        }
    }

    public UnitResult<Error> Delete(Founder founder)
    {
        try
        {
            context.Founders.Remove(founder);
            return UnitResult.Success<Error>();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while delete founder");
            return UnitResult.Failure(GeneralErrors.DatabaseError("Error while delete founder"));
        }
    }
}
