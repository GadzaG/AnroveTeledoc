using System.Linq.Expressions;
using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Shared;
using CSharpFunctionalExtensions;

namespace AnroveTeledoc.Application.Abstractions.Database.Repositories;

public interface IClientsRepository
{
    Task<Result<Guid, Error>> Add(Client client, CancellationToken ct = default);

    Task<Result<Client, Error>> GetBy(
        Expression<Func<Client, bool>> predicate,
        CancellationToken ct = default);

    UnitResult<Error> Delete(Client client);
}
