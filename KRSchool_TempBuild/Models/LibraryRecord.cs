using System;

namespace KRSCHOOL.Models;

public partial class LibraryRecord
{
    [System.ComponentModel.DataAnnotations.Key]
    public int RecordId { get; set; }
    public int BookId { get; set; }
    public int StudentId { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public bool IsReturned { get; set; }

    public virtual Book Book { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
}
