using System;
using System.Collections.Generic;
namespace KRSCHOOL.Models;
public partial class University {
    public int UniversityId { get; set; }
    public string Name { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string City { get; set; } = null!;
    public virtual ICollection<StudentApplication> StudentApplications { get; set; } = new List<StudentApplication>();
}
