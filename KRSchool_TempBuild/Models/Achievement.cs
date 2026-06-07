using System;
using System.Collections.Generic;

namespace KRSCHOOL.Models;

public partial class Achievement
{
    public int AchievementId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? IconPath { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
