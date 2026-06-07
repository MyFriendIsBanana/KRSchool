using System;
using System.Collections.Generic;

namespace KRSCHOOL.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public int UserId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public int? ClassId { get; set; }

    public string? ParentName { get; set; }
    public string? ParentPhone { get; set; }
    public string? ParentTelegram { get; set; }
    public string? ParentTelegramChatId { get; set; }

    public virtual Class? Class { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual User User { get; set; } = null!;
}
