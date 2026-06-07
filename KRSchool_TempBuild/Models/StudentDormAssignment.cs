using System;
namespace KRSCHOOL.Models;
public partial class StudentDormAssignment {
    [System.ComponentModel.DataAnnotations.Key]
    public int AssignmentId { get; set; }
    public int StudentId { get; set; }
    public int RoomId { get; set; }
    public DateTime MoveInDate { get; set; }
    public DateTime? MoveOutDate { get; set; }
    public virtual Student Student { get; set; } = null!;
    public virtual DormRoom DormRoom { get; set; } = null!;
}
