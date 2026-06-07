using System;

namespace KRSCHOOL.Models;

public partial class MedicalRecord
{
    [System.ComponentModel.DataAnnotations.Key]
    public int RecordId { get; set; }
    public int StudentId { get; set; }
    public string? BloodType { get; set; }
    public string? Allergies { get; set; }
    public string? ChronicDiseases { get; set; }
    public string? Vaccinations { get; set; }
    public DateTime LastCheckup { get; set; }

    public virtual Student Student { get; set; } = null!;
}
