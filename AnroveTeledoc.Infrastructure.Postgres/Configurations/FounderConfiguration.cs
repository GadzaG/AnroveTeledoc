using AnroveTeledoc.Domain.Models;
using AnroveTeledoc.Domain.Models.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnroveTeledoc.Infrastructure.Postgres.Configurations;

public static class FounderIndexes
{
    public const string INN = "ux_founders_inn";

    public const string FULL_NAME = "ix_founders_full_name";

    public const string CREATED_AT = "ix_founders_created_at";

    public const string UPDATED_AT = "ix_founders_updated_at";
}

public class FounderConfiguration : IEntityTypeConfiguration<Founder>
{
    public void Configure(EntityTypeBuilder<Founder> builder)
    {
        builder.ToTable("founders");

        builder.HasKey(x => x.Id).HasName("pk_founders");

        builder.Property(x => x.Id)
            .ValueGeneratedNever()
            .HasColumnName("id");

        builder.OwnsOne(x => x.Inn, inn =>
        {
            inn.Property(x => x.Value)
                .HasMaxLength(Inn.MAX_LENGTH)
                .HasColumnName("inn")
                .IsRequired();

            inn.HasIndex(x => x.Value)
                .IsUnique()
                .HasDatabaseName(FounderIndexes.INN);
        });

        builder.Navigation(x => x.Inn)
            .IsRequired();

        builder.OwnsOne(x => x.FullName, fullName =>
        {
            fullName.Property(x => x.FirstName)
                .HasMaxLength(FullName.MAX_PART_LENGTH)
                .HasColumnName("first_name")
                .IsRequired();

            fullName.Property(x => x.LastName)
                .HasMaxLength(FullName.MAX_PART_LENGTH)
                .HasColumnName("last_name")
                .IsRequired();

            fullName.Property(x => x.Patronymic)
                .HasMaxLength(FullName.MAX_PART_LENGTH)
                .HasColumnName("patronymic")
                .IsRequired(false);

            fullName.HasIndex(x => new
                {
                    x.LastName,
                    x.FirstName,
                    x.Patronymic,
                })
                .HasDatabaseName(FounderIndexes.FULL_NAME);
        });

        builder.Navigation(x => x.FullName)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("timezone('utc', now())");

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired()
            .HasDefaultValueSql("timezone('utc', now())");

        builder.HasIndex(x => x.CreatedAt)
            .HasDatabaseName(FounderIndexes.CREATED_AT);

        builder.HasIndex(x => x.UpdatedAt)
            .HasDatabaseName(FounderIndexes.UPDATED_AT);
    }
}
