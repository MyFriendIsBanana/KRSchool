using System;
namespace KRSCHOOL.Models;
public partial class Warehouse {
    public int WarehouseId { get; set; }
    public string Name { get; set; } = null!;
    public string? Location { get; set; }
}
