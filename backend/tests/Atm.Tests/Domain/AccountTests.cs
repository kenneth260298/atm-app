using Atm.Api.Domain;

namespace Atm.Tests.Domain;

public class AccountTests
{
    public static TheoryData<decimal> InvalidAmounts => new()
    {
        0m,
        -1m,
        0.001m,
        Account.MaxAmount + 0.01m
    };

    private static Account CreateAccount(int id = 1, decimal balance = 100m) =>
        new(id, $"Account {id}", balance);

    // Constructor

    [Fact]
    public void Constructor_WithValidData_SetsPropertiesAndStartsEmpty()
    {
        var account = new Account(1, "Checking", 250m);

        Assert.Equal(1, account.Id);
        Assert.Equal("Checking", account.Name);
        Assert.Equal(250m, account.Balance);
        Assert.Equal(0, account.Version);
        Assert.Empty(account.Transactions);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithBlankName_Throws(string name)
    {
        Assert.Throws<ArgumentException>(() => new Account(1, name, 0m));
    }

    [Fact]
    public void Constructor_WithNegativeBalance_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Account(1, "Checking", -1m));
    }

    // Deposit

    [Fact]
    public void Deposit_WithValidAmount_IncreasesBalanceAndRecordsTransaction()
    {
        var account = CreateAccount(balance: 100m);
        var before = DateTime.UtcNow;

        var transaction = account.Deposit(50.25m);

        Assert.Equal(150.25m, account.Balance);
        Assert.Equal(1, account.Version);
        Assert.Same(transaction, Assert.Single(account.Transactions));
        Assert.Equal(account.Id, transaction.AccountId);
        Assert.Equal(TransactionType.Deposit, transaction.Type);
        Assert.Equal(50.25m, transaction.Amount);
        Assert.Equal(150.25m, transaction.BalanceAfter);
        Assert.Null(transaction.CounterpartyAccountId);
        Assert.InRange(transaction.CreatedAtUtc, before, DateTime.UtcNow);
    }

    [Fact]
    public void Deposit_WithMaxAmount_Succeeds()
    {
        var account = CreateAccount(balance: 0m);

        account.Deposit(Account.MaxAmount);

        Assert.Equal(Account.MaxAmount, account.Balance);
    }

    [Theory]
    [MemberData(nameof(InvalidAmounts))]
    public void Deposit_WithInvalidAmount_ThrowsAndLeavesAccountUnchanged(decimal amount)
    {
        var account = CreateAccount(balance: 100m);

        var exception = Assert.Throws<InvalidAmountException>(() => account.Deposit(amount));

        Assert.Equal(amount, exception.Amount);
        AssertUnchanged(account, expectedBalance: 100m);
    }

    // Withdraw

    [Fact]
    public void Withdraw_WithValidAmount_DecreasesBalanceAndRecordsTransaction()
    {
        var account = CreateAccount(balance: 100m);

        var transaction = account.Withdraw(30m);

        Assert.Equal(70m, account.Balance);
        Assert.Equal(1, account.Version);
        Assert.Same(transaction, Assert.Single(account.Transactions));
        Assert.Equal(TransactionType.Withdrawal, transaction.Type);
        Assert.Equal(30m, transaction.Amount);
        Assert.Equal(70m, transaction.BalanceAfter);
        Assert.Null(transaction.CounterpartyAccountId);
    }

    [Fact]
    public void Withdraw_EntireBalance_LeavesZero()
    {
        var account = CreateAccount(balance: 100m);

        account.Withdraw(100m);

        Assert.Equal(0m, account.Balance);
    }

    [Fact]
    public void Withdraw_MoreThanBalance_ThrowsAndLeavesAccountUnchanged()
    {
        var account = CreateAccount(id: 1, balance: 100m);

        var exception = Assert.Throws<InsufficientFundsException>(() => account.Withdraw(100.01m));

        Assert.Equal(1, exception.AccountId);
        Assert.Equal(100m, exception.Balance);
        Assert.Equal(100.01m, exception.Requested);
        AssertUnchanged(account, expectedBalance: 100m);
    }

    [Theory]
    [MemberData(nameof(InvalidAmounts))]
    public void Withdraw_WithInvalidAmount_ThrowsAndLeavesAccountUnchanged(decimal amount)
    {
        var account = CreateAccount(balance: 100m);

        Assert.Throws<InvalidAmountException>(() => account.Withdraw(amount));

        AssertUnchanged(account, expectedBalance: 100m);
    }

    // TransferTo

    [Fact]
    public void TransferTo_WithValidAmount_MovesMoneyAndRecordsBothSides()
    {
        var source = CreateAccount(id: 1, balance: 100m);
        var destination = CreateAccount(id: 2, balance: 20m);

        var (outgoing, incoming) = source.TransferTo(destination, 40m);

        Assert.Equal(60m, source.Balance);
        Assert.Equal(60m, destination.Balance);
        Assert.Equal(1, source.Version);
        Assert.Equal(1, destination.Version);

        Assert.Same(outgoing, Assert.Single(source.Transactions));
        Assert.Equal(1, outgoing.AccountId);
        Assert.Equal(TransactionType.TransferOut, outgoing.Type);
        Assert.Equal(40m, outgoing.Amount);
        Assert.Equal(60m, outgoing.BalanceAfter);
        Assert.Equal(2, outgoing.CounterpartyAccountId);

        Assert.Same(incoming, Assert.Single(destination.Transactions));
        Assert.Equal(2, incoming.AccountId);
        Assert.Equal(TransactionType.TransferIn, incoming.Type);
        Assert.Equal(40m, incoming.Amount);
        Assert.Equal(60m, incoming.BalanceAfter);
        Assert.Equal(1, incoming.CounterpartyAccountId);
    }

    [Fact]
    public void TransferTo_SameAccount_ThrowsAndLeavesAccountUnchanged()
    {
        var account = CreateAccount(id: 1, balance: 100m);

        Assert.Throws<SameAccountTransferException>(() => account.TransferTo(account, 10m));

        AssertUnchanged(account, expectedBalance: 100m);
    }

    [Fact]
    public void TransferTo_MoreThanBalance_ThrowsAndLeavesBothAccountsUnchanged()
    {
        var source = CreateAccount(id: 1, balance: 100m);
        var destination = CreateAccount(id: 2, balance: 20m);

        Assert.Throws<InsufficientFundsException>(() => source.TransferTo(destination, 150m));

        AssertUnchanged(source, expectedBalance: 100m);
        AssertUnchanged(destination, expectedBalance: 20m);
    }

    [Theory]
    [MemberData(nameof(InvalidAmounts))]
    public void TransferTo_WithInvalidAmount_ThrowsAndLeavesBothAccountsUnchanged(decimal amount)
    {
        var source = CreateAccount(id: 1, balance: 100m);
        var destination = CreateAccount(id: 2, balance: 20m);

        Assert.Throws<InvalidAmountException>(() => source.TransferTo(destination, amount));

        AssertUnchanged(source, expectedBalance: 100m);
        AssertUnchanged(destination, expectedBalance: 20m);
    }

    [Fact]
    public void TransferTo_NullDestination_Throws()
    {
        var account = CreateAccount();

        Assert.Throws<ArgumentNullException>(() => account.TransferTo(null!, 10m));
    }

    // History

    [Fact]
    public void Operations_AppendTransactionsInOrderWithRunningBalance()
    {
        var account = CreateAccount(id: 1, balance: 0m);
        var other = CreateAccount(id: 2, balance: 0m);

        account.Deposit(100m);
        account.Withdraw(30m);
        account.TransferTo(other, 20m);

        Assert.Equal(3, account.Version);
        Assert.Collection(
            account.Transactions,
            t => Assert.Equal((TransactionType.Deposit, 100m), (t.Type, t.BalanceAfter)),
            t => Assert.Equal((TransactionType.Withdrawal, 70m), (t.Type, t.BalanceAfter)),
            t => Assert.Equal((TransactionType.TransferOut, 50m), (t.Type, t.BalanceAfter)));
    }

    private static void AssertUnchanged(Account account, decimal expectedBalance)
    {
        Assert.Equal(expectedBalance, account.Balance);
        Assert.Equal(0, account.Version);
        Assert.Empty(account.Transactions);
    }
}
