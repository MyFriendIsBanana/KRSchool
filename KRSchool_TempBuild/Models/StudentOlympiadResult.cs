using System;
namespace KRSCHOOL.Models;
public partial class StudentOlympiadResult {
    [System.ComponentModel.DataAnnotations.Key]
    public int ResultId { get; set; }
    public int StudentId { get; set; }
    public int OlympiadId { get; set; }
    public string RankOrScore { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
    public virtual Olympiad Olympiad { get; set; } = null!;
}
