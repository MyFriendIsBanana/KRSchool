using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class DormRoom {
    [System.ComponentModel.DataAnnotations.Key]
    public int RoomId { get; set; }
    public int DormId { get; set; }
    public string RoomNumber { get; set; } = null!;
    public int Capacity { get; set; }
    public virtual Dormitory Dormitory { get; set; } = null!;
    public virtual ICollection<StudentDormAssignment> StudentDormAssignments { get; set; } = new List<StudentDormAssignment>();
}
