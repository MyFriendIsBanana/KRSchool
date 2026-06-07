using System;
namespace KRSCHOOL.Models;
public partial class Alumni {
    public int AlumniId { get; set; }
    public int StudentId { get; set; }
    public int GraduationYear { get; set; }
    public string? ContactEmail { get; set; }
    public virtual Student Student { get; set; } = null!;
}
