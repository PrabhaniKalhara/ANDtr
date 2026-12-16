using ANDtrSafetyMvc.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ANDtrSafetyMvc.Controllers;

[Authorize(Policy = "Employees")]
public class NotificationsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var items = await db.Notifications.Where(n => n.EmployeeId == userId)
            .Include(n => n.Comment).ThenInclude(c => c!.Author)
            .Include(n => n.Comment).ThenInclude(c => c!.ReviewNotice).ThenInclude(i => i!.Review)
            .OrderByDescending(n => n.CreatedAt).Take(100).AsNoTracking().ToListAsync();
        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var notification = await db.Notifications.FirstOrDefaultAsync(n => n.NotificationId == id && n.EmployeeId == userId);
        if (notification is not null)
        {
            notification.IsRead = true;
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        await db.Notifications.Where(n => n.EmployeeId == userId && !n.IsRead).ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        return RedirectToAction(nameof(Index));
    }
}
