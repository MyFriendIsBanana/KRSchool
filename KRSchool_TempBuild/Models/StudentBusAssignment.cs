using System;
namespace KRSCHOOL.Models;
public partial class StudentBusAssignment {
    [System.ComponentModel.DataAnnotations.Key]
    public int AssignmentId { get; set; }
    public int StudentId { get; set; }
    public int RouteId { get; set; }
    public string StopName { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
    public virtual BusRoute BusRoute { get; set; } = null!;
}
