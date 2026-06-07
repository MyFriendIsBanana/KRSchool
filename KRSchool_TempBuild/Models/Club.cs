using System;
using System.Collections.Generic;

namespace KRSCHOOL.Models;

public partial class Club
{
    public int ClubId { get; set; }

    public string ClubName { get; set; } = null!;

    public int? TeacherId { get; set; }

    public string? Description { get; set; }

    public virtual Teacher? Teacher { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
