using System;
namespace KRSCHOOL.Models;
public partial class StudentCourseEnrollment {
    [System.ComponentModel.DataAnnotations.Key]
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public virtual Student Student { get; set; } = null!;
    public virtual OnlineCourse Course { get; set; } = null!;
}
