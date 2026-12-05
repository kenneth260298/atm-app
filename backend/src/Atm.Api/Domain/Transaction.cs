namespace Atm.Api.Domain;

/// <summary>
/// An immutable ledger entry. Only <see cref="Account"/> creates transactions,
/// so every balance change always leaves a matching record.
/// </summary>
public class Transaction
{
    // Required by EF Core to materialize entities from the database.
    private Transaction()
    {
    }

    internal Transaction(
        int accountId,
        TransactionType type,
        decimal amount,
        decimal balanceAfter,
        int? counterpartyAccountId)
    {
        AccountId = accountId;
        Type = type;
        Amount = amount;
        BalanceAfter = balanceAfter;
        CounterpartyAccountId = counterpartyAccountId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public int Id { get; private set; }

    public int AccountId { get; private set; }

    public TransactionType Type { get; private set; }

    /// <summary>Always positive; <see cref="Type"/> tells the direction.</summary>
    public decimal Amount { get; private set; }

    public decimal BalanceAfter { get; private set; }

    /// <summary>The other account of a transfer; null for deposits and withdrawals.</summary>
    public int? CounterpartyAccountId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
}
