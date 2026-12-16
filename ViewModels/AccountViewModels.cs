using System.ComponentModel.DataAnnotations;
using ANDtrSafetyMvc.Models;

namespace ANDtrSafetyMvc.ViewModels;

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class CreateUserViewModel
{
    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required, MinLength(8), DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
    [Required]
    public string Role { get; set; } = "Employee";
    [StringLength(160)]
    public string? Organization { get; set; }
    [StringLength(80)]
    public string? Department { get; set; }
    [StringLength(40)]
    public string? EmployeeCode { get; set; }
}

public class AdminUserRowViewModel
{
    public ApplicationUser User { get; set; } = new();
    public string Role { get; set; } = string.Empty;
}
