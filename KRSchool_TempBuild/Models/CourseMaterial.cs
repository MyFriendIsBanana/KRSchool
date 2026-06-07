using System;
namespace KRSCHOOL.Models;
public partial class CourseMaterial {
    [System.ComponentModel.DataAnnotations.Key]
    public int MaterialId { get; set; }
    public int ModuleId { get; set; }
    public string FilePath { get; set; } = null!;
    public string Type { get; set; } = null!;
    public virtual CourseModule Module { get; set; } = null!;
}
