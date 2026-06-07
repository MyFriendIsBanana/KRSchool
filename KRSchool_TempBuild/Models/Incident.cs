using System;
namespace KRSCHOOL.Models;
public partial class Incident {
    public int IncidentId { get; set; }
    public int StudentId { get; set; }
    public DateTime Date { get; set; }
    public string Location { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Severity { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
}
