using System;
namespace KRSCHOOL.Models;
public partial class LessonPlan {
    [System.ComponentModel.DataAnnotations.Key]
    public int PlanId { get; set; }
    public int TeacherId { get; set; }
    public int TopicId { get; set; }
    public string Content { get; set; } = null!;
    public string? RequiredResources { get; set; }
    public virtual Teacher Teacher { get; set; } = null!;
    public virtual Topic Topic { get; set; } = null!;
}
