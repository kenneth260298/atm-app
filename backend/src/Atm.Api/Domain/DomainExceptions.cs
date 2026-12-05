namespace Atm.Api.Domain;

/// <summary>Base type for business rule violations. Mapped to 400 unless a subtype says otherwise.</summary>
public class DomainException : Exception
{
    public DomainException(string message)
        : base(message)
    {
    }
}

public class InvalidAmountException : DomainException
{
    public InvalidAmountException(decimal amount)
        : base($"Amount must be greater than zero, at most {Account.MaxAmount}, and have at most two decimal places. Received: {amount}.")
    {
        Amount = amount;
    }

    public decimal Amount { get; }
}

public class InsufficientFundsException : DomainException
{
    public InsufficientFundsException(int accountId, decimal balance, decimal requested)
        : base($"Account {accountId} has insufficient funds. Balance: {balance}, requested: {requested}.")
    {
        AccountId = accountId;
        Balance = balance;
        Requested = requested;
    }

    public int AccountId { get; }

    public decimal Balance { get; }

    public decimal Requested { get; }
}

public class SameAccountTransferException : DomainException
{
    public SameAccountTransferException(int accountId)
        : base($"Cannot transfer from account {accountId} to itself.")
    {
        AccountId = accountId;
    }

    public int AccountId { get; }
}

public class AccountNotFoundException : DomainException
{
    public AccountNotFoundException(int accountId)
        : base($"Account {accountId} was not found.")
    {
        AccountId = accountId;
    }

    public int AccountId { get; }
}
