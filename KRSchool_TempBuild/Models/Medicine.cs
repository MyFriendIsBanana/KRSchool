using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class Medicine {
    public int MedicineId { get; set; }
    public string Name { get; set; } = null!;
    public int Quantity { get; set; }
    public DateTime ExpiryDate { get; set; }
    public virtual ICollection<MedicineDispensation> MedicineDispensations { get; set; } = new List<MedicineDispensation>();
}
