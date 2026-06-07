using System;
using System.Collections.Generic;

namespace KRSCHOOL.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public int StudentId { get; set; }

    public int SubjectId { get; set; }

    public int TeacherId { get; set; }

    public DateOnly Date { get; set; }

    public int Value { get; set; }

    public string? GradeType { get; set; }

    public virtual Student Student { get; set; } = null!;

    public virtual Subject Subject { get; set; } = null!;

    public virtual Teacher Teacher { get; set; } = null!;
}
