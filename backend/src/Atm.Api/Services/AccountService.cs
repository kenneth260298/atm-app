using Atm.Api.Contracts;
using Atm.Api.Data;
using Atm.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Atm.Api.Services;

/// <summary>
/// Application use cases: loads the aggregates, lets the domain apply the rules,
/// and saves everything with a single SaveChanges so each operation is atomic.
/// </summary>
public class AccountService : IAccountService
{
    private readonly AtmDbContext _db;

    public AccountService(AtmDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<AccountResponse>> GetAccountsAsync(CancellationToken cancellationToken)
    {
        return await _db.Accounts
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .Select(a => new AccountResponse(a.Id, a.Name, a.Balance))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TransactionResponse>> GetTransactionsAsync(
        int accountId,
        CancellationToken cancellationToken)
    {
        // Distinguish "unknown account" (404) from "account with no history" (empty list).
        var accountExists = await _db.Accounts.AnyAsync(a => a.Id == accountId, cancellationToken);
        if (!accountExists)
        {
            throw new AccountNotFoundException(accountId);
        }

        return await _db.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.CreatedAtUtc)
            .ThenByDescending(t => t.Id) // Tie-breaker for entries with the same timestamp.
            .Select(t => new TransactionResponse(
                t.Id,
                t.AccountId,
                t.Type,
                t.Amount,
                t.BalanceAfter,
                t.CounterpartyAccountId,
                t.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<AccountResponse> DepositAsync(int accountId, decimal amount, CancellationToken cancellationToken)
    {
        var account = await GetAccountAsync(accountId, cancellationToken);

        account.Deposit(amount);
        await _db.SaveChangesAsync(cancellationToken);

        return AccountResponse.FromDomain(account);
    }

    public async Task<AccountResponse> WithdrawAsync(int accountId, decimal amount, CancellationToken cancellationToken)
    {
        var account = await GetAccountAsync(accountId, cancellationToken);

        account.Withdraw(amount);
        await _db.SaveChangesAsync(cancellationToken);

        return AccountResponse.FromDomain(account);
    }

    public async Task<TransferResponse> TransferAsync(TransferRequest request, CancellationToken cancellationToken)
    {
        var source = await GetAccountAsync(request.FromAccountId, cancellationToken);

        // Same id returns the already tracked entity, and the domain rejects the self-transfer.
        var destination = await GetAccountAsync(request.ToAccountId, cancellationToken);

        source.TransferTo(destination, request.Amount);

        // Both balances, both versions and both transactions are saved in one database transaction.
        await _db.SaveChangesAsync(cancellationToken);

        return new TransferResponse(AccountResponse.FromDomain(source), AccountResponse.FromDomain(destination));
    }

    private async Task<Account> GetAccountAsync(int accountId, CancellationToken cancellationToken)
    {
        return await _db.Accounts.FindAsync([accountId], cancellationToken)
            ?? throw new AccountNotFoundException(accountId);
    }
}
