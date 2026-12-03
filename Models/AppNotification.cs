namespace ANDtrSafetyMvc.Models;

public class AppNotification
{
    public int NotificationId { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public ApplicationUser? Employee { get; set; }
    public int? CommentId { get; set; }
    public ReviewComment? Comment { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; }
}
