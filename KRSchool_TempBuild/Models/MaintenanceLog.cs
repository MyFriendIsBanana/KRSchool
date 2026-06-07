using System;
namespace KRSCHOOL.Models;
public partial class MaintenanceLog {
    [System.ComponentModel.DataAnnotations.Key]
    public int LogId { get; set; }
    public int RequestId { get; set; }
    public string RepairedBy { get; set; } = null!;
    public decimal Cost { get; set; }
    public DateTime DateFixed { get; set; }
    public virtual MaintenanceRequest Request { get; set; } = null!;
}
