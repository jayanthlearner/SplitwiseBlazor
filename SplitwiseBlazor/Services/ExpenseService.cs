using SplitwiseBlazor.Data;
using SplitwiseBlazor.Models;

namespace SplitwiseBlazor.Services;

public class ExpenseService
{
    private readonly AppDbContext _context;
    public ExpenseService(AppDbContext context) => _context = context;

    public async Task AddExpense(int groupId, string desc, decimal amount, int paidByUserId)
    {
        var members = _context.GroupMembers.Where(g => g.GroupId == groupId).ToList();
        var split = amount / members.Count;

        var expense = new Expense
        {
            GroupId = groupId,
            Description = desc,
            Amount = amount,
            PaidByUserId = paidByUserId
        };

        foreach (var m in members)
            expense.Splits.Add(new ExpenseSplit { UserId = m.UserId, Amount = split });

        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();
    }
}
