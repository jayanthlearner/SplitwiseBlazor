using SplitwiseBlazor.Data;
using SplitwiseBlazor.Models;

public class BalanceService
{
    private readonly AppDbContext _db;

    public BalanceService(AppDbContext db)
    {
        _db = db;
    }

    public List<BalanceDto> GetGroupBalances(int groupId)
    {
        var balances = new Dictionary<int, BalanceDto>();

        var users = _db.GroupMembers
            .Where(g => g.GroupId == groupId)
            .Select(g => g.User)
            .ToList();

        foreach (var u in users)
        {
            balances[u.Id] = new BalanceDto
            {
                UserId = u.Id,
                UserName = u.Name,
                Balance = 0
            };
        }

        foreach (var e in _db.Expenses.Where(e => e.GroupId == groupId))
        {
            balances[e.PaidByUserId].Balance += e.Amount;

            foreach (var s in _db.ExpenseSplits.Where(s => s.ExpenseId == e.Id))
            {
                balances[s.UserId].Balance -= s.Amount;
            }
        }

        return balances.Values.ToList();
    }
}
