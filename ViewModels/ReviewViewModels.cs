using ANDtrSafetyMvc.Models;

namespace ANDtrSafetyMvc.ViewModels;

public class CreateReviewViewModel
{
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(150)]
    public string Title { get; set; } = string.Empty;
    [System.ComponentModel.DataAnnotations.StringLength(2000)]
    public string? Description { get; set; }
}

public class ReviewListViewModel
{
    public string? Search { get; set; }
    public string SortBy { get; set; } = "updated";
    public bool ShowArchived { get; set; }
    public List<Review> Reviews { get; set; } = new();
}

public class ReviewDetailsViewModel
{
    public Review Review { get; set; } = new();
    public bool CanEdit { get; set; }
}

public class ShareReviewViewModel
{
    public Review Review { get; set; } = new();
    public List<ApplicationUser> Customers { get; set; } = new();
    public string CustomerId { get; set; } = string.Empty;
    public bool IncludeNoticeDetails { get; set; } = true;
    public bool IncludeRiskLevels { get; set; } = true;
    public bool IncludeFindings { get; set; } = true;
    public bool IncludeInternalEmployeeComments { get; set; }
    public bool IncludeInternalCompanyNotes { get; set; }
    public bool IncludeRecommendations { get; set; } = true;
}

public class SharedReviewDetailsViewModel
{
    public ReviewShare Share { get; set; } = new();
    public Review Review { get; set; } = new();
}
