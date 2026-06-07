using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class MaintenanceRequest {
    [System.ComponentModel.DataAnnotations.Key]
    public int RequestId { get; set; }
    public int? EquipmentId { get; set; }
    public int ReportedByUserId { get; set; }
    public string Description { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTime DateReported { get; set; }
    public virtual Equipment? Equipment { get; set; }
    public virtual User ReportedByUser { get; set; } = null!;
    public virtual ICollection<MaintenanceLog> MaintenanceLogs { get; set; } = new List<MaintenanceLog>();
}
