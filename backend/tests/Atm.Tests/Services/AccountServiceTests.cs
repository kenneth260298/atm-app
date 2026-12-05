using Atm.Api.Contracts;
using Atm.Api.Data;
using Atm.Api.Domain;
using Atm.Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Atm.Tests.Services;

/// <summary>
/// Service tests against a real relational database (SQLite in memory),
/// so SaveChanges, the seed and the concurrency token are actually exercised.
/// </summary>
public class AccountServiceTests : IDisposable
{
    // The in-memory database lives as long as this connection stays open.
    private readonly SqliteConnection _connection;

    public AccountServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        using var db = CreateDbContext();
        db.Database.EnsureCreated(); // Seeds Checking (1,000) and Savings (5,000).
    }

    public void Dispose() => _connection.Dispose();

    private AtmDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<AtmDbContext>().UseSqlite(_connection).Options);

    // Each call uses its own DbContext, like a separate HTTP request.
    private AccountService CreateService() => new(CreateDbContext());

    [Fact]
    public async Task GetAccounts_ReturnsSeededAccounts()
    {
        var accounts = await CreateService().GetAccountsAsync(CancellationToken.None);

        Assert.Equal(
            [new AccountResponse(1, "Checking", 1_000m), new AccountResponse(2, "Savings", 5_000m)],
            accounts);
    }

    [Fact]
    public async Task Deposit_PersistsBalanceAndTransaction()
    {
        var result = await CreateService().DepositAsync(1, 100m, CancellationToken.None);

        Assert.Equal(1_100m, result.Balance);
        var history = await CreateService().GetTransactionsAsync(1, CancellationToken.None);
        var transaction = Assert.Single(history);
        Assert.Equal(TransactionType.Deposit, transaction.Type);
        Assert.Equal(1_100m, transaction.BalanceAfter);
    }

    [Fact]
    public async Task Withdraw_WithInsufficientFunds_ThrowsAndSavesNothing()
    {
        await Assert.ThrowsAsync<InsufficientFundsException>(
            () => CreateService().WithdrawAsync(1, 2_000m, CancellationToken.None));

        var accounts = await CreateService().GetAccountsAsync(CancellationToken.None);
        Assert.Equal(1_000m, accounts[0].Balance);
        Assert.Empty(await CreateService().GetTransactionsAsync(1, CancellationToken.None));
    }

    [Fact]
    public async Task Transfer_PersistsBothAccountsAndBothTransactions()
    {
        var result = await CreateService().TransferAsync(new TransferRequest(1, 2, 300m), CancellationToken.None);

        Assert.Equal(700m, result.FromAccount.Balance);
        Assert.Equal(5_300m, result.ToAccount.Balance);

        var outgoing = Assert.Single(await CreateService().GetTransactionsAsync(1, CancellationToken.None));
        var incoming = Assert.Single(await CreateService().GetTransactionsAsync(2, CancellationToken.None));
        Assert.Equal((TransactionType.TransferOut, 2), (outgoing.Type, outgoing.CounterpartyAccountId));
        Assert.Equal((TransactionType.TransferIn, 1), (incoming.Type, incoming.CounterpartyAccountId));
    }

    [Fact]
    public async Task Transfer_ToUnknownAccount_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<AccountNotFoundException>(
            () => CreateService().TransferAsync(new TransferRequest(1, 99, 10m), CancellationToken.None));

        Assert.Equal(99, exception.AccountId);
    }

    [Fact]
    public async Task GetTransactions_ReturnsNewestFirst()
    {
        var service = CreateService();
        await service.DepositAsync(1, 10m, CancellationToken.None);
        await service.WithdrawAsync(1, 5m, CancellationToken.None);

        var history = await CreateService().GetTransactionsAsync(1, CancellationToken.None);

        Assert.Equal([TransactionType.Withdrawal, TransactionType.Deposit], history.Select(t => t.Type));
    }

    [Fact]
    public async Task GetTransactions_UnknownAccount_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<AccountNotFoundException>(
            () => CreateService().GetTransactionsAsync(99, CancellationToken.None));
    }

    [Fact]
    public async Task ConcurrentUpdates_SecondSaveThrowsConcurrencyException()
    {
        // Two "requests" read the same version of the account...
        using var first = CreateDbContext();
        using var second = CreateDbContext();
        var accountInFirst = await first.Accounts.SingleAsync(a => a.Id == 1);
        var accountInSecond = await second.Accounts.SingleAsync(a => a.Id == 1);

        // ...the first one saves, so the version in the database changes...
        accountInFirst.Withdraw(800m);
        await first.SaveChangesAsync();

        // ...and the second one is rejected instead of overwriting the balance.
        accountInSecond.Withdraw(800m);
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => second.SaveChangesAsync());
    }
}
