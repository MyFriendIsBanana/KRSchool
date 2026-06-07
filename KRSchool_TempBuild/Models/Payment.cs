using System;

namespace KRSCHOOL.Models;

public partial class Payment
{
    public int PaymentId { get; set; }
    public int ParentId { get; set; }
    public decimal Amount { get; set; }
    public DateTime DatePaid { get; set; }
    public string Description { get; set; } = null!;

    public virtual Parent Parent { get; set; } = null!;
}
