using ANDtrSafetyMvc.Models;

namespace ANDtrSafetyMvc.ViewModels;

public class NoticeSearchViewModel
{
    public string? SearchTerm { get; set; }
    public string? Manufacturer { get; set; }
    public string? DeviceType { get; set; }
    public string? SeverityClass { get; set; }
    public DateOnly? DateFrom { get; set; }
    public DateOnly? DateTo { get; set; }
    public List<string> Manufacturers { get; set; } = new();
    public List<string> DeviceTypes { get; set; } = new();
    public List<string> SeverityClasses { get; set; } = new();
    public List<Notice> Results { get; set; } = new();
}
