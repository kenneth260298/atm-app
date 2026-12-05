namespace Atm.Api.Domain;

/// <summary>
/// Aggregate root: owns the balance and its transaction history.
/// All balance changes go through its methods, which enforce the business rules.
/// </summary>
public class Account
{
    /// <summary>Maximum amount allowed in a single operation, as an ATM would enforce.</summary>
    public const decimal MaxAmount = 10_000m;

    private readonly List<Transaction> _transactions = new();

    // Required by EF Core to materialize entities from the database.
    private Account()
    {
        Name = string.Empty;
    }

    public Account(int id, string name, decimal initialBalance)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Account name is required.", nameof(name));
        }

        if (initialBalance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialBalance), "Initial balance cannot be negative.");
        }

        Id = id;
        Name = name;
        Balance = initialBalance;
    }

    public int Id { get; private set; }

    public string Name { get; private set; }

    public decimal Balance { get; private set; }

    /// <summary>
    /// Incremented on every balance change. Used as an optimistic concurrency token,
    /// so two requests that read the same version cannot both save.
    /// </summary>
    public int Version { get; private set; }

    /// <summary>Only the transactions loaded or created in this unit of work.</summary>
    public IReadOnlyCollection<Transaction> Transactions => _transactions;

    public Transaction Deposit(decimal amount)
    {
        EnsureValidAmount(amount);

        return ApplyChange(amount, TransactionType.Deposit, amount, counterpartyAccountId: null);
    }

    public Transaction Withdraw(decimal amount)
    {
        EnsureValidAmount(amount);
        EnsureSufficientFunds(amount);

        return ApplyChange(-amount, TransactionType.Withdrawal, amount, counterpartyAccountId: null);
    }

    public (Transaction Outgoing, Transaction Incoming) TransferTo(Account destination, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(destination);

        // Validate everything before touching either balance.
        EnsureValidAmount(amount);

        if (destination.Id == Id)
        {
            throw new SameAccountTransferException(Id);
        }

        EnsureSufficientFunds(amount);

        var outgoing = ApplyChange(-amount, TransactionType.TransferOut, amount, destination.Id);
        var incoming = destination.ApplyChange(amount, TransactionType.TransferIn, amount, Id);

        return (outgoing, incoming);
    }

    private Transaction ApplyChange(decimal balanceDelta, TransactionType type, decimal amount, int? counterpartyAccountId)
    {
        Balance += balanceDelta;
        Version++;

        var transaction = new Transaction(Id, type, amount, Balance, counterpartyAccountId);
        _transactions.Add(transaction);

        return transaction;
    }

    private void EnsureSufficientFunds(decimal amount)
    {
        if (amount > Balance)
        {
            throw new InsufficientFundsException(Id, Balance, amount);
        }
    }

    private static void EnsureValidAmount(decimal amount)
    {
        // Money is stored with two decimal places; reject anything finer instead of rounding silently.
        if (amount <= 0 || amount > MaxAmount || decimal.Round(amount, 2) != amount)
        {
            throw new InvalidAmountException(amount);
        }
    }
}
