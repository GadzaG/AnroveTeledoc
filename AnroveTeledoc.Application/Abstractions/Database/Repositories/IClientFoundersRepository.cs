using System.Linq.Expressions;
using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Shared;
using CSharpFunctionalExtensions;

namespace AnroveTeledoc.Application.Abstractions.Database.Repositories;

public interface IClientFoundersRepository
{
    Task<UnitResult<Error>> Add(ClientFounder clientFounder, CancellationToken ct = default);

    Task<Result<ClientFounder, Error>> GetBy(Expression<Func<ClientFounder, bool>> predicate, CancellationToken ct = default);

    UnitResult<Error> Delete(ClientFounder clientFounder, CancellationToken ct = default);
}
