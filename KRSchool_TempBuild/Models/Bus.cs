using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class Bus {
    public int BusId { get; set; }
    public string LicensePlate { get; set; } = null!;
    public int Capacity { get; set; }
    public string? DriverName { get; set; }
    public virtual ICollection<BusRoute> BusRoutes { get; set; } = new List<BusRoute>();
}
