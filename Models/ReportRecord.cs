namespace ANDtrSafetyMvc.Models;

public class ReportRecord
{
    public int ReportId { get; set; }
    public int ReviewId { get; set; }
    public Review? Review { get; set; }
    public string GeneratedById { get; set; } = string.Empty;
    public ApplicationUser? GeneratedBy { get; set; }
    public string Format { get; set; } = "PDF";
    public string FileName { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}
