using ANDtrSafetyMvc.Data;
using ANDtrSafetyMvc.Models;
using ANDtrSafetyMvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ANDtrSafetyMvc.Controllers;

[Authorize(Policy = "Employees")]
public class ReportsController(AppDbContext db, IPdfReportService pdf) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Download(int id)
    {
        var review = await db.Reviews
            .Include(r => r.Employee)
            .Include(r => r.Items).ThenInclude(i => i.Notice)
            .Include(r => r.Items).ThenInclude(i => i.Comments).ThenInclude(c => c.Author)
            .FirstOrDefaultAsync(r => r.ReviewId == id);
        if (review is null) return NotFound();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        if (!User.IsInRole("Admin") && review.EmployeeId != userId) return Forbid();

        var bytes = pdf.CreateReviewReport(review);
        var fileName = $"Risk-Review-{review.ReviewId}-{DateTime.UtcNow:yyyyMMdd-HHmm}.pdf";
        db.Reports.Add(new ReportRecord { ReviewId = review.ReviewId, GeneratedById = userId, FileName = fileName, Format = "PDF" });
        await db.SaveChangesAsync();
        return File(bytes, "application/pdf", fileName);
    }
}
