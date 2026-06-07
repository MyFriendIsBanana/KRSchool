using System;
namespace KRSCHOOL.Models;
public partial class Payroll {
    public int PayrollId { get; set; }
    public int UserId { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal Bonus { get; set; }
    public decimal NetPaid { get; set; }
    public virtual User User { get; set; } = null!;
}
