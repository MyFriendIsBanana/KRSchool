using System;
namespace KRSCHOOL.Models;
public partial class VideoLesson {
    [System.ComponentModel.DataAnnotations.Key]
    public int VideoId { get; set; }
    public int CourseId { get; set; }
    public string Url { get; set; } = null!;
    public int DurationMins { get; set; }
    public virtual OnlineCourse Course { get; set; } = null!;
}
