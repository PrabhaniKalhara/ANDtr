using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ANDtrSafetyMvc.Controllers;

public class HomeController : Controller
{
    [AllowAnonymous]
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToAction("Login", "Account");
        if (User.IsInRole("Customer")) return RedirectToAction("Index", "SharedReviews");
        if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
        return RedirectToAction("Index", "Reviews");
    }

    [AllowAnonymous]
    public IActionResult Error() => View();
}
