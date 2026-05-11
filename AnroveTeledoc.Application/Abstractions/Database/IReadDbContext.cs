using AnroveTeledoc.Domain.Models;

namespace AnroveTeledoc.Application.Abstractions.Database;

public interface IReadDbContext
{
    IQueryable<Client> ClientsQueryable { get; }

    IQueryable<ClientFounder> ClientFoundersQueryable { get; }

    IQueryable<Founder> FoundersQueryable { get; }
}
