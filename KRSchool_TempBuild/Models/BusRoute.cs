using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class BusRoute {
    [System.ComponentModel.DataAnnotations.Key]
    public int RouteId { get; set; }
    public int BusId { get; set; }
    public string RouteName { get; set; } = null!;
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public virtual Bus Bus { get; set; } = null!;
    public virtual ICollection<StudentBusAssignment> StudentBusAssignments { get; set; } = new List<StudentBusAssignment>();
}
