using System;
namespace KRSCHOOL.Models;
public partial class Announcement {
    public int AnnouncementId { get; set; }
    public int AuthorUserId { get; set; }
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
    public int? TargetRoleId { get; set; }
    public DateTime PublishDate { get; set; }
    public virtual User AuthorUser { get; set; } = null!;
    public virtual Role? TargetRole { get; set; }
}
