using Atm.Api.Contracts;

namespace Atm.Api.Services;

public interface IAccountService
{
    Task<IReadOnlyList<AccountResponse>> GetAccountsAsync(CancellationToken cancellationToken);

    /// <summary>Newest first.</summary>
    Task<IReadOnlyList<TransactionResponse>> GetTransactionsAsync(int accountId, CancellationToken cancellationToken);

    Task<AccountResponse> DepositAsync(int accountId, decimal amount, CancellationToken cancellationToken);

    Task<AccountResponse> WithdrawAsync(int accountId, decimal amount, CancellationToken cancellationToken);

    Task<TransferResponse> TransferAsync(TransferRequest request, CancellationToken cancellationToken);
}
