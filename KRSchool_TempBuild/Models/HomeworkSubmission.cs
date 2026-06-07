using System;

namespace KRSCHOOL.Models;

public partial class HomeworkSubmission
{
    [System.ComponentModel.DataAnnotations.Key]
    public int SubmissionId { get; set; }
    public int ScheduleId { get; set; }
    public int StudentId { get; set; }
    public DateTime SubmissionDate { get; set; }
    public string? FilePath { get; set; }
    public string? TeacherFeedback { get; set; }
    public int? GradeValue { get; set; }

    public virtual Schedule Schedule { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
}
