using System;
using System.Collections.Generic;

namespace KRSCHOOL.Models;

public partial class Schedule
{
    public int ScheduleId { get; set; }

    public int ClassId { get; set; }

    public int SubjectId { get; set; }

    public int TeacherId { get; set; }

    public int DayOfWeek { get; set; }

    public int LessonNumber { get; set; }

    public string? Room { get; set; }
    
    public string? HomeworkText { get; set; }
    
    public string? HomeworkFilePath { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    
    public virtual ICollection<HomeworkSubmission> HomeworkSubmissions { get; set; } = new List<HomeworkSubmission>();

    public virtual Class Class { get; set; } = null!;

    public virtual Subject Subject { get; set; } = null!;

    public virtual Teacher Teacher { get; set; } = null!;
}
