using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class Vendor {
    public int VendorId { get; set; }
    public string Name { get; set; } = null!;
    public string? ContactInfo { get; set; }
    public string? Category { get; set; }
    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
