using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class Staff {
    public int StaffId { get; set; }
    public int? UserId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Position { get; set; } = null!;
    public DateTime HireDate { get; set; }
    public virtual User? User { get; set; }
    public virtual ICollection<StaffAttendance> StaffAttendances { get; set; } = new List<StaffAttendance>();
}
