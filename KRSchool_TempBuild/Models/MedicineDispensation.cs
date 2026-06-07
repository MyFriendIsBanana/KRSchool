using System;
namespace KRSCHOOL.Models;
public partial class MedicineDispensation {
    [System.ComponentModel.DataAnnotations.Key]
    public int DispensationId { get; set; }
    public int MedicineId { get; set; }
    public int StudentId { get; set; }
    public int Quantity { get; set; }
    public DateTime Date { get; set; }
    public virtual Medicine Medicine { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
}
