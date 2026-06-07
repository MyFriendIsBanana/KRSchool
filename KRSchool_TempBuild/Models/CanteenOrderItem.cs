using System;
namespace KRSCHOOL.Models;
public partial class CanteenOrderItem {
    [System.ComponentModel.DataAnnotations.Key]
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public int DishId { get; set; }
    public int Quantity { get; set; }
    public virtual CanteenOrder Order { get; set; } = null!;
    public virtual CanteenDish Dish { get; set; } = null!;
}
