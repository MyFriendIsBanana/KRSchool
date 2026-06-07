using System;
namespace KRSCHOOL.Models;
public partial class Invoice {
    public int InvoiceId { get; set; }
    public int VendorId { get; set; }
    public decimal Amount { get; set; }
    public bool IsPaid { get; set; }
    public DateTime Date { get; set; }
    public virtual Vendor Vendor { get; set; } = null!;
}
