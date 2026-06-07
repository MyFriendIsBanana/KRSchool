using System;

namespace KRSCHOOL.Models;

public partial class SchoolEvent
{
    [System.ComponentModel.DataAnnotations.Key]
    public int EventId { get; set; }
    public string Title { get; set; } = null!;
    public DateTime EventDate { get; set; }
    public string? Location { get; set; }
    public string? Description { get; set; }
}
