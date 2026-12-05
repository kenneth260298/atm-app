using Atm.Api.Domain;

namespace Atm.Api.Contracts;

public record TransactionResponse(
    int Id,
    int AccountId,
    TransactionType Type,
    decimal Amount,
    decimal BalanceAfter,
    int? CounterpartyAccountId,
    DateTime CreatedAtUtc);
