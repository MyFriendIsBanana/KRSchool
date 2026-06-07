using System;
using System.Collections.Generic;

namespace KRSCHOOL.Models;

public partial class ChatMessage
{
    [System.ComponentModel.DataAnnotations.Key]
    public int MessageId { get; set; }

    public int SenderId { get; set; }

    public int ReceiverId { get; set; }

    public string Content { get; set; } = null!;

    public DateTime Timestamp { get; set; }

    public bool IsRead { get; set; }

    public virtual User Sender { get; set; } = null!;

    public virtual User Receiver { get; set; } = null!;
}
