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

    public int RoleId { get; set; }

    public bool IsActive { get; set; }

    public string? AvatarPath { get; set; }
    public string? ThemePreference { get; set; }

    public virtual Role Role { get; set; } = null!;

    public virtual Student? Student { get; set; }
    public virtual Parent? Parent { get; set; }
    public virtual Teacher? Teacher { get; set; }

    public string? TelegramChatId { get; set; }
    public DateTime? LastActivity { get; set; }

    public virtual ICollection<ChatMessage> SentMessages { get; set; } = new List<ChatMessage>();
    public virtual ICollection<ChatMessage> ReceivedMessages { get; set; } = new List<ChatMessage>();
}
