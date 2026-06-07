using System;

namespace KRSCHOOL.Models;

public partial class Equipment
{
    public int EquipmentId { get; set; }
    public string Name { get; set; } = null!;
    public string? InventoryNumber { get; set; }
    public string? Category { get; set; } // Меблі, IT, Спорт
    public int? RoomNumber { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public decimal? Cost { get; set; }
    public bool IsInGoodCondition { get; set; }
}
