using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class Budget {
    public int BudgetId { get; set; }
    public int Year { get; set; }
    public decimal TotalAmount { get; set; }
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
