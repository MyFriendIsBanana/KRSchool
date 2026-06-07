using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class OnlineCourse {
    [System.ComponentModel.DataAnnotations.Key]
    public int CourseId { get; set; }
    public int SubjectId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public virtual Subject Subject { get; set; } = null!;
    public virtual ICollection<CourseModule> CourseModules { get; set; } = new List<CourseModule>();
    public virtual ICollection<VideoLesson> VideoLessons { get; set; } = new List<VideoLesson>();
    public virtual ICollection<StudentCourseEnrollment> StudentCourseEnrollments { get; set; } = new List<StudentCourseEnrollment>();
}
