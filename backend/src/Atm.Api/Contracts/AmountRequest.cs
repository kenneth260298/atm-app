namespace Atm.Api.Contracts;

/// <summary>Body for deposits and withdrawals. Amount rules are enforced by the domain.</summary>
public record AmountRequest(decimal Amount);
