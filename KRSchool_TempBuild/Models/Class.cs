using System;
using System.Collections.Generic;

namespace KRSCHOOL.Models;

public partial class Class
{
    public int ClassId { get; set; }

    public string ClassName { get; set; } = null!;

    public int EntryYear { get; set; }

    public int? ClassTeacherId { get; set; }

    public virtual Teacher? ClassTeacher { get; set; }

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
