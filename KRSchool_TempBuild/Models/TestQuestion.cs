using System;
using System.Collections.Generic;

namespace KRSCHOOL.Models;

public partial class TestQuestion
{
    [System.ComponentModel.DataAnnotations.Key]
    public int QuestionId { get; set; }

    public int TestId { get; set; }

    public string QuestionText { get; set; } = null!;
    public string? QuestionType { get; set; }
    public int? Points { get; set; }

    public virtual Test Test { get; set; } = null!;

    public virtual ICollection<TestOption> TestOptions { get; set; } = new List<TestOption>();
}
