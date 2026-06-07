using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class Dormitory {
    [System.ComponentModel.DataAnnotations.Key]
    public int DormId { get; set; }
    public string Name { get; set; } = null!;
    public int Capacity { get; set; }
    public virtual ICollection<DormRoom> DormRooms { get; set; } = new List<DormRoom>();
}
