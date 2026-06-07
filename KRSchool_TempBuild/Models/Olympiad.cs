using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class Olympiad {
    public int OlympiadId { get; set; }
    public int SubjectId { get; set; }
    public string Level { get; set; } = null!;
    public DateTime Date { get; set; }
    public virtual Subject Subject { get; set; } = null!;
    public virtual ICollection<StudentOlympiadResult> StudentOlympiadResults { get; set; } = new List<StudentOlympiadResult>();
}
