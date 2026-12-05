using Atm.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Atm.Api.Data.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");

        builder.HasKey(a => a.Id);

        // Accounts are fixed and seeded with known ids; the API never creates them.
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.Name)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.Balance).HasPrecision(18, 2);

        // Optimistic concurrency: EF adds "WHERE Version = @original" to every UPDATE
        // and throws DbUpdateConcurrencyException if no row matches.
        builder.Property(a => a.Version).IsConcurrencyToken();

        builder.HasMany(a => a.Transactions)
            .WithOne()
            .HasForeignKey(t => t.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        // The domain exposes a read-only collection; EF reads and writes the private list.
        builder.Navigation(a => a.Transactions).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasData(
            new Account(1, "Checking", 1_000m),
            new Account(2, "Savings", 5_000m));
    }
}
