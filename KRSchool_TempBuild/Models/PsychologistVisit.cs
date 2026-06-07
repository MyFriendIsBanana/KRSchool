using System;
namespace KRSCHOOL.Models;
public partial class PsychologistVisit {
    [System.ComponentModel.DataAnnotations.Key]
    public int VisitId { get; set; }
    public int StudentId { get; set; }
    public int PsychologistUserId { get; set; }
    public DateTime Date { get; set; }
    public string? Notes { get; set; }
    public virtual Student Student { get; set; } = null!;
    public virtual User PsychologistUser { get; set; } = null!;
}
