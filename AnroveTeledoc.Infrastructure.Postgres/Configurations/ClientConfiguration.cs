using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Models.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnroveTeledoc.Infrastructure.Postgres.Configurations;

public static class ClientIndexes
{
    public const string TITLE = "ux_clients_title";

    public const string INN = "ux_clients_inn";

    public const string TYPE = "ix_clients_type";

    public const string CREATED_AT = "ix_clients_created_at";

    public const string UPDATED_AT = "ix_clients_updated_at";
}

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("clients");

        builder.HasKey(x => x.Id).HasName("pk_clients");

        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasColumnName("id");

        builder.OwnsOne(x => x.Title, b =>
        {
            b.Property(x => x.Value)
                .HasMaxLength(ClientTitle.MAX_LENGTH)
                .HasColumnName("title")
                .IsRequired();

            b.HasIndex(x => x.Value)
                .IsUnique()
                .HasDatabaseName(ClientIndexes.TITLE);
        });

        builder.Navigation(x => x.Title)
            .IsRequired();

        builder.OwnsOne(x => x.Inn, b =>
        {
            b.Property(x => x.Value)
                .HasMaxLength(Inn.MAX_LENGTH)
                .HasColumnName("inn")
                .IsRequired();

            b.HasIndex(x => x.Value)
                .IsUnique()
                .HasDatabaseName(ClientIndexes.INN);
        });

        builder.Navigation(x => x.Inn)
            .IsRequired();

        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(16)
            .HasColumnName("type")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("timezone('utc', now())");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired()
            .HasDefaultValueSql("timezone('utc', now())");

        builder.HasIndex(x => x.Type)
            .HasDatabaseName(ClientIndexes.TYPE);

        builder.HasIndex(x => x.CreatedAt)
            .HasDatabaseName(ClientIndexes.CREATED_AT);

        builder.HasIndex(x => x.UpdatedAt)
            .HasDatabaseName(ClientIndexes.UPDATED_AT);
    }
}
