using AnroveTeledoc.Application.Abstractions.Database;
using AnroveTeledoc.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AnroveTeledoc.Infrastructure.Postgres;

public class AndoveTeledocDbContext(DbContextOptions<AndoveTeledocDbContext> options)
    : DbContext(options), IReadDbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AndoveTeledocDbContext).Assembly);
    }

    public DbSet<Client> Clients => Set<Client>();

    public DbSet<Founder> Founders => Set<Founder>();

    public DbSet<ClientFounder> ClientsFounders => Set<ClientFounder>();

    public IQueryable<Client> ClientsQueryable => Clients.AsQueryable().AsNoTracking();
    public IQueryable<ClientFounder> ClientFoundersQueryable => ClientsFounders.AsQueryable().AsNoTracking();
    public IQueryable<Founder> FoundersQueryable => Founders.AsQueryable().AsNoTracking();
}