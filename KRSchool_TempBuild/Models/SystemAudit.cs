using System;
using System.ComponentModel.DataAnnotations;

namespace KRSCHOOL.Models;

public partial class SystemAudit
{
    [Key]
    public int LogId { get; set; }
    public string TableName { get; set; }
    public string Action { get; set; }
    public string OldValue { get; set; }
    public string NewValue { get; set; }
    public string ChangedBy { get; set; }
    public DateTime ChangeDate { get; set; }
}
