using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class SurveyQuestion {
    [System.ComponentModel.DataAnnotations.Key]
    public int QuestionId { get; set; }
    public int SurveyId { get; set; }
    public string Text { get; set; } = null!;
    public virtual Survey Survey { get; set; } = null!;
    public virtual ICollection<SurveyResponse> SurveyResponses { get; set; } = new List<SurveyResponse>();
}
