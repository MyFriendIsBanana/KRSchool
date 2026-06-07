using System;
using System.Collections.Generic;

namespace KRSCHOOL.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string? OriginalPassword { get; set; }

    public string RoleName { get; set; } = null!;

    public bool IsActive { get; set; }

    public string? AvatarPath { get; set; }
    public string? ThemePreference { get; set; }

    public virtual Student? Student { get; set; }
    public virtual Teacher? Teacher { get; set; }

    public string? TelegramChatId { get; set; }
    public DateTime? LastActivity { get; set; }
}
