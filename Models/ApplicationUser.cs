using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ANDtrSafetyMvc.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(160)]
    public string? Organization { get; set; }

    [StringLength(80)]
    public string? Department { get; set; }

    [StringLength(40)]
    public string? EmployeeCode { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
