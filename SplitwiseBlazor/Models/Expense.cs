namespace SplitwiseBlazor.Models;

public class Expense
{
    public int Id { get; set; }
    public string Description { get; set; }
    public decimal Amount { get; set; }

    public int GroupId { get; set; }
    public int PaidByUserId { get; set; }
    public UserProfile PaidBy { get; set; }

    public List<ExpenseSplit> Splits { get; set; } = new();
}
