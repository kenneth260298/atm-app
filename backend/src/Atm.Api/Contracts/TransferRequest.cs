namespace Atm.Api.Contracts;

public record TransferRequest(int FromAccountId, int ToAccountId, decimal Amount);
