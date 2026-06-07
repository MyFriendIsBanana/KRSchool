using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class Survey {
    public int SurveyId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime EndDate { get; set; }
    public virtual ICollection<SurveyQuestion> SurveyQuestions { get; set; } = new List<SurveyQuestion>();
}
