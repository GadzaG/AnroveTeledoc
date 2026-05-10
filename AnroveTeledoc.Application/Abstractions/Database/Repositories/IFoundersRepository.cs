using System.Linq.Expressions;
using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Shared;
using CSharpFunctionalExtensions;

namespace AnroveTeledoc.Application.Abstractions.Database.Repositories;

public interface IFoundersRepository
{
    Task<Result<Guid, Error>> Add(Founder founder, CancellationToken ct = default);

    Task<Result<Founder, Error>> GetBy(
        Expression<Func<Founder, bool>> predicate,
        CancellationToken ct = default);

    UnitResult<Error> Delete(Founder founder);
}