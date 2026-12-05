using Atm.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Atm.Api.Data.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");

        builder.HasKey(t => t.Id);

        // Stored as text so the table is readable without knowing the enum values.
        builder.Property(t => t.Type)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(t => t.Amount).HasPrecision(18, 2);

        builder.Property(t => t.BalanceAfter).HasPrecision(18, 2);

        // MySQL DATETIME has no time zone, so values come back as Unspecified.
        // Mark them as UTC on read so they serialize with a "Z" suffix.
        builder.Property(t => t.CreatedAtUtc)
            .HasConversion(
                value => value,
                value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

        // Supports "history of an account, newest first". It also serves as the FK index.
        builder.HasIndex(t => new { t.AccountId, t.CreatedAtUtc });
    }
}
