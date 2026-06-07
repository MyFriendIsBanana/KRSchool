using System;
using System.Collections.Generic;

namespace KRSCHOOL.Models;

public partial class Test
{
    public int TestId { get; set; }

    public int SubjectId { get; set; }

    public int TeacherId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public virtual Subject Subject { get; set; } = null!;

    public virtual Teacher Teacher { get; set; } = null!;

    public virtual ICollection<TestQuestion> TestQuestions { get; set; } = new List<TestQuestion>();

    public virtual ICollection<StudentTestResult> StudentTestResults { get; set; } = new List<StudentTestResult>();
}
