using System;
using System.Collections.Generic;

namespace KRSCHOOL.Models;

public partial class Book
{
    public int BookId { get; set; }
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public string ISBN { get; set; } = null!;
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }

    public virtual ICollection<LibraryRecord> LibraryRecords { get; set; } = new List<LibraryRecord>();
}
