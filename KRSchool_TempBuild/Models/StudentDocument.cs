using System;
namespace KRSCHOOL.Models;
public partial class StudentDocument {
    [System.ComponentModel.DataAnnotations.Key]
    public int DocumentId { get; set; }
    public int StudentId { get; set; }
    public string DocumentType { get; set; } = null!;
    public string FilePath { get; set; } = null!;
    public DateTime UploadDate { get; set; }
    public virtual Student Student { get; set; } = null!;
}
