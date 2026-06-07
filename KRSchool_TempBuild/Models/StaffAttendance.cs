using System;
namespace KRSCHOOL.Models;
public partial class StaffAttendance {
    [System.ComponentModel.DataAnnotations.Key]
    public int AttendanceId { get; set; }
    public int StaffId { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; } = null!;
    public virtual Staff Staff { get; set; } = null!;
}
