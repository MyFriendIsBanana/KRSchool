using System;

namespace KRSCHOOL.Models;

public partial class CanteenDish
{
    [System.ComponentModel.DataAnnotations.Key]
    public int DishId { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public string? Category { get; set; } // Перші страви, Напої тощо
    public int Calories { get; set; }
}
