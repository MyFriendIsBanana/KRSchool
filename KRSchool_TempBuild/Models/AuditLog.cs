using System;

namespace KRSCHOOL.Models;

public partial class AuditLog
{
    [System.ComponentModel.DataAnnotations.Key]
    public int LogId { get; set; }
    
    public int? UserId { get; set; }
    
    public string Action { get; set; } = null!;
    
    public string Details { get; set; } = null!;
    
    public DateTime Timestamp { get; set; }
    
    public virtual User? User { get; set; }
}
