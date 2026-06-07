using System;
using System.Collections.Generic;

namespace KRSCHOOL.Models;

public partial class StudentTestResult
{
    [System.ComponentModel.DataAnnotations.Key]
    public int ResultId { get; set; }

    public int StudentId { get; set; }

    public int TestId { get; set; }

    public int Score { get; set; }

    public int MaxScore { get; set; }

    public DateTime DateTaken { get; set; }

    public virtual Student Student { get; set; } = null!;

    public virtual Test Test { get; set; } = null!;
}
