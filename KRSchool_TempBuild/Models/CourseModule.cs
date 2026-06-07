using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class CourseModule {
    [System.ComponentModel.DataAnnotations.Key]
    public int ModuleId { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = null!;
    public int ModuleOrder { get; set; }
    public virtual OnlineCourse Course { get; set; } = null!;
    public virtual ICollection<CourseMaterial> CourseMaterials { get; set; } = new List<CourseMaterial>();
}
