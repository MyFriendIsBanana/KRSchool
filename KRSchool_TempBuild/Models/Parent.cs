using System;
using System.Collections.Generic;

namespace KRSCHOOL.Models;

public partial class Parent
{
    public int ParentId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Phone { get; set; }

    public string? TelegramUsername { get; set; }

    public string? TelegramChatId { get; set; }
    public int? UserId { get; set; }
    public virtual User? User { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
