using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class Topic {
    public int TopicId { get; set; }
    public int SubjectId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int OrderInSyllabus { get; set; }
    public virtual Subject Subject { get; set; } = null!;
    public virtual ICollection<LessonPlan> LessonPlans { get; set; } = new List<LessonPlan>();
}
