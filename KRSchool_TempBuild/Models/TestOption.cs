using System;
using System.Collections.Generic;

namespace KRSCHOOL.Models;

public partial class TestOption
{
    [System.ComponentModel.DataAnnotations.Key]
    public int OptionId { get; set; }

    public int QuestionId { get; set; }

    public string OptionText { get; set; } = null!;

    public bool IsCorrect { get; set; }

    public virtual TestQuestion Question { get; set; } = null!;
}
