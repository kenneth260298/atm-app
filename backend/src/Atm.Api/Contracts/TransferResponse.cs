namespace Atm.Api.Contracts;

/// <summary>Both accounts after the transfer, so the client can refresh them in one go.</summary>
public record TransferResponse(AccountResponse FromAccount, AccountResponse ToAccount);
