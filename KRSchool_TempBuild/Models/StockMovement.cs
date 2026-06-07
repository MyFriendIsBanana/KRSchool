using System;
namespace KRSCHOOL.Models;
public partial class StockMovement {
    [System.ComponentModel.DataAnnotations.Key]
    public int MovementId { get; set; }
    public int EquipmentId { get; set; }
    public string? FromLocation { get; set; }
    public string ToLocation { get; set; } = null!;
    public DateTime Date { get; set; }
    public int? MovedByUserId { get; set; }
    public virtual Equipment Equipment { get; set; } = null!;
    public virtual User? MovedByUser { get; set; }
}
