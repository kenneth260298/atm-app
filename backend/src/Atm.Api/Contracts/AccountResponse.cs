using Atm.Api.Domain;

namespace Atm.Api.Contracts;

public record AccountResponse(int Id, string Name, decimal Balance)
{
    public static AccountResponse FromDomain(Account account) =>
        new(account.Id, account.Name, account.Balance);
}
