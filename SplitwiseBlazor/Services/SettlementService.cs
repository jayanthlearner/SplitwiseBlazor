using SplitwiseBlazor.Models;

namespace SplitwiseBlazor.Services;

public class SettlementService
{
    public List<SettlementDto> Calculate(List<BalanceDto> balances)
    {
        var debtors = balances.Where(b => b.Balance < 0).ToList();
        var creditors = balances.Where(b => b.Balance > 0).ToList();

        var result = new List<SettlementDto>();
        int i = 0, j = 0;

        while (i < debtors.Count && j < creditors.Count)
        {
            var amt = Math.Min(-debtors[i].Balance, creditors[j].Balance);

            result.Add(new SettlementDto
            {
                From = debtors[i].UserName,
                To = creditors[j].UserName,
                Amount = amt
            });

            debtors[i].Balance += amt;
            creditors[j].Balance -= amt;

            if (debtors[i].Balance == 0) i++;
            if (creditors[j].Balance == 0) j++;
        }

        return result;
    }
}
