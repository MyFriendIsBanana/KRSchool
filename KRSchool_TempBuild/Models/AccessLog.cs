using System;

namespace KRSCHOOL.Models;

public partial class AccessLog
{
    [System.ComponentModel.DataAnnotations.Key]
    public int LogId { get; set; }
    public int StudentId { get; set; }
    public DateTime AccessTime { get; set; }
    public string Direction { get; set; } = null!; // "Вхід" або "Вихід"

    public virtual Student Student { get; set; } = null!;
}
