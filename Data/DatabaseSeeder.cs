using ANDtrSafetyMvc.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ANDtrSafetyMvc.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await db.Database.EnsureCreatedAsync();

        foreach (var role in new[] { "Admin", "Employee", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        await CreateUserAsync(userManager, "admin@safetynotice.local", "System Administrator", "Admin@12345", "Admin", "AND Safety Portal", "IT");
        await CreateUserAsync(userManager, "employee@safetynotice.local", "Demo Employee", "Employee@12345", "Employee", "AND Safety Portal", "Risk Analysis");
        await CreateUserAsync(userManager, "customer@safetynotice.local", "Demo Customer", "Customer@12345", "Customer", "ABC Medical", null);

        if (!await db.Notices.AnyAsync())
        {
            var notices = new List<Notice>
            {
                new() { NoticeNumber = "SN-2026-001", Title = "Patient monitor battery overheating", DeviceName = "Pulse Monitor PM-4", Manufacturer = "Northstar Medical", DeviceType = "Patient Monitor", ProblemType = "Overheating / Fire Risk", SeverityClass = "Class I", DatePublished = new DateOnly(2026, 1, 15), Summary = "A batch of patient monitors may overheat during extended charging due to a battery-pack defect.", SafetyInformation = "The manufacturer reported that a limited production batch may experience excessive battery temperature while connected to the charger. Staff should inspect serial numbers and remove affected units from charging stations until the battery pack is replaced.", RecommendedAction = "Check the serial-number range, stop charging affected devices, label them out of service, and arrange manufacturer replacement." },
                new() { NoticeNumber = "SN-2026-002", Title = "Infusion pump delivery rate may drift", DeviceName = "FlowCare IV-2", Manufacturer = "MedAxis Systems", DeviceType = "Infusion Pump", ProblemType = "Incorrect Dose Delivery", SeverityClass = "Class I", DatePublished = new DateOnly(2026, 2, 4), Summary = "A software timing issue can cause the displayed infusion rate to differ from the delivered rate under a specific configuration.", SafetyInformation = "The issue occurs after a prolonged pause/resume sequence on devices running firmware 2.3.1. The manufacturer advises additional independent checks while the corrective update is installed.", RecommendedAction = "Verify firmware version, follow the interim monitoring procedure, and schedule the approved software update." },
                new() { NoticeNumber = "SN-2026-003", Title = "Defibrillator screen may freeze", DeviceName = "Rescue D5", Manufacturer = "CardioWorks", DeviceType = "Defibrillator", ProblemType = "Display Failure", SeverityClass = "Class II", DatePublished = new DateOnly(2026, 3, 10), Summary = "The user interface may freeze during a rapid menu transition, delaying access to configuration screens.", SafetyInformation = "The therapy delivery function is not affected in the reported cases. Users may experience delayed access to configuration information until the device is restarted.", RecommendedAction = "Follow the user manual restart steps and install firmware 5.1 when available." },
                new() { NoticeNumber = "SN-2026-004", Title = "Sterilizer door seal leakage", DeviceName = "SterilPro 700", Manufacturer = "CleanTech Instruments", DeviceType = "Sterilizer", ProblemType = "Seal / Pressure Leak", SeverityClass = "Class II", DatePublished = new DateOnly(2026, 4, 22), Summary = "A door seal may not maintain the expected pressure during selected cycles.", SafetyInformation = "If the cycle aborts or the pressure indicator is outside the validated range, the load must not be released for clinical use.", RecommendedAction = "Inspect the seal before use, quarantine failed loads, and arrange a seal inspection." },
                new() { NoticeNumber = "SN-2026-005", Title = "Portable X-ray stand locking pin", DeviceName = "MobileRay X1", Manufacturer = "Imaging Dynamics", DeviceType = "Imaging Equipment", ProblemType = "Mechanical Stability", SeverityClass = "Class II", DatePublished = new DateOnly(2026, 5, 6), Summary = "The locking pin on selected mobile stands may not fully engage after repositioning.", SafetyInformation = "A stand that is not locked may move unexpectedly. Do not rely on the visual indicator alone; check pin engagement before positioning the unit.", RecommendedAction = "Inspect the locking pin and discontinue use of stands that do not lock securely." },
                new() { NoticeNumber = "SN-2026-006", Title = "Syringe pump keypad response delay", DeviceName = "DoseMate S3", Manufacturer = "MedAxis Systems", DeviceType = "Syringe Pump", ProblemType = "Control Response", SeverityClass = "Class III", DatePublished = new DateOnly(2026, 6, 18), Summary = "A keypad response delay can occur after the device has been idle for a long period.", SafetyInformation = "The manufacturer has not identified an impact on the stored infusion parameters. Users should verify each selection on the display before starting therapy.", RecommendedAction = "Verify settings before starting and apply the maintenance patch at the next planned service." },
                new() { NoticeNumber = "SN-2026-007", Title = "Ultrasound probe cable insulation", DeviceName = "SonoView P8", Manufacturer = "ClearWave Health", DeviceType = "Diagnostic Imaging", ProblemType = "Electrical / Insulation", SeverityClass = "Class II", DatePublished = new DateOnly(2026, 7, 2), Summary = "Cable insulation may crack near the strain-relief point after repeated bending.", SafetyInformation = "Visible cracks or exposed shielding indicate that the probe must be removed from service and assessed by qualified service personnel.", RecommendedAction = "Inspect cable condition, remove damaged probes from use, and request replacement where required." },
                new() { NoticeNumber = "SN-2026-008", Title = "Oxygen concentrator alarm volume", DeviceName = "OxyHome 5", Manufacturer = "AirBridge Medical", DeviceType = "Respiratory Device", ProblemType = "Alarm / Notification", SeverityClass = "Class III", DatePublished = new DateOnly(2026, 8, 11), Summary = "An alarm configuration may reset to a lower volume after a power interruption.", SafetyInformation = "The concentration function is not affected by the reported configuration issue. Confirm audible alarm settings after a power interruption.", RecommendedAction = "Check alarm volume during routine checks and apply the configuration update." }
            };
            db.Notices.AddRange(notices);
            await db.SaveChangesAsync();
        }

        // Seed one example review and a customer share so all three demo roles have a useful first screen.
        if (!await db.Reviews.AnyAsync())
        {
            var employee = await userManager.FindByEmailAsync("employee@safetynotice.local");
            var customer = await userManager.FindByEmailAsync("customer@safetynotice.local");
            var noticeOne = await db.Notices.FirstOrDefaultAsync(n => n.NoticeNumber == "SN-2026-001");
            var noticeTwo = await db.Notices.FirstOrDefaultAsync(n => n.NoticeNumber == "SN-2026-003");
            if (employee is not null && customer is not null && noticeOne is not null && noticeTwo is not null)
            {
                var review = new Review
                {
                    EmployeeId = employee.Id,
                    Title = "ABC Medical - Device Safety Review",
                    Description = "Demonstration review with two sample device notices. Replace this sample with a real customer review.",
                    Status = "In progress",
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    UpdatedAt = DateTime.UtcNow.AddHours(-3)
                };
                db.Reviews.Add(review);
                await db.SaveChangesAsync();

                var itemOne = new ReviewNotice { ReviewId = review.ReviewId, NoticeId = noticeOne.NoticeId, RiskLevel = "High" };
                var itemTwo = new ReviewNotice { ReviewId = review.ReviewId, NoticeId = noticeTwo.NoticeId, RiskLevel = "Medium" };
                db.ReviewNotices.AddRange(itemOne, itemTwo);
                await db.SaveChangesAsync();

                db.ReviewComments.AddRange(
                    new ReviewComment { ReviewNoticeId = itemOne.ReviewNoticeId, AuthorId = employee.Id, CommentText = "Confirm the affected serial-number range with the biomedical team before the next charging cycle." },
                    new ReviewComment { ReviewNoticeId = itemTwo.ReviewNoticeId, AuthorId = employee.Id, CommentText = "Check firmware revision and verify that the restart guidance is available to users." });
                db.ReviewShares.Add(new ReviewShare
                {
                    ReviewId = review.ReviewId,
                    CustomerId = customer.Id,
                    SharedById = employee.Id,
                    IsActive = true,
                    IncludeNoticeDetails = true,
                    IncludeRiskLevels = true,
                    IncludeFindings = true,
                    IncludeInternalEmployeeComments = false,
                    IncludeInternalCompanyNotes = false,
                    IncludeRecommendations = true
                });
                await db.SaveChangesAsync();
            }
        }
    }

    private static async Task CreateUserAsync(UserManager<ApplicationUser> manager, string email, string fullName, string password, string role, string? organization, string? department)
    {
        var user = await manager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
                Organization = organization,
                Department = department,
                CreatedAt = DateTime.UtcNow
            };
            var result = await manager.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException("Could not create demo user: " + string.Join("; ", result.Errors.Select(e => e.Description)));
        }
        if (!await manager.IsInRoleAsync(user, role))
            await manager.AddToRoleAsync(user, role);
    }
}
