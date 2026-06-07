using System;
namespace KRSCHOOL.Models;
public partial class BehaviorRecord {
    [System.ComponentModel.DataAnnotations.Key]
    public int RecordId { get; set; }
    public int StudentId { get; set; }
    public int TeacherId { get; set; }
    public DateTime Date { get; set; }
    public string Type { get; set; } = null!;
    public string Description { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
    public virtual Teacher Teacher { get; set; } = null!;
}
