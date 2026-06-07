using System;
using System.ComponentModel.DataAnnotations;

namespace KRSCHOOL.Models
{
    public partial class Cabinet
    {
        [Key]
        public int CabinetId { get; set; }
        public string Name { get; set; } = null!;
        public string Type { get; set; } = "Клас"; // Клас, Лабораторія, Спортзал
        public int Capacity { get; set; } = 30;
    }
}
