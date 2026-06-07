using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class CanteenOrder {
    [System.ComponentModel.DataAnnotations.Key]
    public int OrderId { get; set; }
    public int StudentId { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime OrderDate { get; set; }
    public virtual Student Student { get; set; } = null!;
    public virtual ICollection<CanteenOrderItem> CanteenOrderItems { get; set; } = new List<CanteenOrderItem>();
}
