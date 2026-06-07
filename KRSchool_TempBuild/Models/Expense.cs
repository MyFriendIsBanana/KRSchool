using System;
namespace KRSCHOOL.Models;
public partial class Expense {
    public int ExpenseId { get; set; }
    public int BudgetId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = null!;
    public virtual Budget Budget { get; set; } = null!;
}
