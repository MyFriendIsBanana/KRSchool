using System;
namespace KRSCHOOL.Models;
public partial class StudentApplication {
    [System.ComponentModel.DataAnnotations.Key]
    public int ApplicationId { get; set; }
    public int StudentId { get; set; }
    public int UniversityId { get; set; }
    public string Status { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
    public virtual University University { get; set; } = null!;
}
