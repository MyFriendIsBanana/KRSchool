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
    public DateTime? CreatedAt { get; set; } = DateTime.Now;

    public string? ParentContact { get; set; }

    public int? ClassId { get; set; }

    public int? ParentId { get; set; }

    public virtual Parent? Parent { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual Class? Class { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual User User { get; set; } = null!;

    public virtual ICollection<Club> Clubs { get; set; } = new List<Club>();

    public virtual ICollection<StudentTestResult> StudentTestResults { get; set; } = new List<StudentTestResult>();

    public virtual ICollection<Achievement> Achievements { get; set; } = new List<Achievement>();
}
