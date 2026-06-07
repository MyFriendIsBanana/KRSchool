using System;
namespace KRSCHOOL.Models;
public partial class SurveyResponse {
    [System.ComponentModel.DataAnnotations.Key]
    public int ResponseId { get; set; }
    public int QuestionId { get; set; }
    public int UserId { get; set; }
    public string ResponseText { get; set; } = null!;
    public virtual SurveyQuestion Question { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}
