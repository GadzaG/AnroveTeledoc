using AnroveTeledoc.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnroveTeledoc.Infrastructure.Postgres.Configurations;

public static class ClientFounderIndexes
{
    public const string CLIENT_ID = "ix_client_founders_client_id";

    public const string FOUNDER_ID = "ix_client_founders_founder_id";

    public const string CREATED_AT = "ix_client_founders_created_at";
}

public class ClientFounderConfiguration : IEntityTypeConfiguration<ClientFounder>
{
    public void Configure(EntityTypeBuilder<ClientFounder> builder)
    {
        builder.ToTable("client_founders");

        builder.HasKey(x => new
            {
                x.ClientId,
                x.FounderId,
            })
            .HasName("pk_client_founders");

        builder.Property(x => x.ClientId)
            .HasColumnName("client_id")
            .IsRequired();

        builder.Property(x => x.FounderId)
            .HasColumnName("founder_id")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("timezone('utc', now())");

        builder.HasOne<Client>()
            .WithMany()
            .HasForeignKey(x => x.ClientId)
            .HasConstraintName("fk_client_founders_clients_client_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Founder>()
            .WithMany()
            .HasForeignKey(x => x.FounderId)
            .HasConstraintName("fk_client_founders_founders_founder_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.ClientId)
            .HasDatabaseName(ClientFounderIndexes.CLIENT_ID);

        builder.HasIndex(x => x.FounderId)
            .HasDatabaseName(ClientFounderIndexes.FOUNDER_ID);

        builder.HasIndex(x => x.CreatedAt)
            .HasDatabaseName(ClientFounderIndexes.CREATED_AT);
    }
}
