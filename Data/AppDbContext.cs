using ANDtrSafetyMvc.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ANDtrSafetyMvc.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Notice> Notices => Set<Notice>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ReviewNotice> ReviewNotices => Set<ReviewNotice>();
    public DbSet<ReviewComment> ReviewComments => Set<ReviewComment>();
    public DbSet<ReviewShare> ReviewShares => Set<ReviewShare>();
    public DbSet<AppNotification> Notifications => Set<AppNotification>();
    public DbSet<ReportRecord> Reports => Set<ReportRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Explicit primary keys for entities whose key property does not follow
        // EF Core's default "Id" or "<EntityName>Id" naming convention.
        builder.Entity<ReviewComment>().HasKey(c => c.CommentId);
        builder.Entity<ReviewShare>().HasKey(s => s.ShareId);
        builder.Entity<AppNotification>().HasKey(n => n.NotificationId);
        builder.Entity<ReportRecord>().HasKey(r => r.ReportId);

        builder.Entity<Notice>().HasIndex(n => n.NoticeNumber).IsUnique();
        builder.Entity<Notice>().HasIndex(n => new { n.Manufacturer, n.DeviceType, n.SeverityClass });
        builder.Entity<Review>().HasOne(r => r.Employee).WithMany().HasForeignKey(r => r.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ReviewNotice>().HasIndex(ri => new { ri.ReviewId, ri.NoticeId }).IsUnique();
        builder.Entity<ReviewNotice>().HasOne(ri => ri.Review).WithMany(r => r.Items).HasForeignKey(ri => ri.ReviewId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ReviewNotice>().HasOne(ri => ri.Notice).WithMany(n => n.ReviewNotices).HasForeignKey(ri => ri.NoticeId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ReviewComment>().HasOne(c => c.ReviewNotice).WithMany(ri => ri.Comments).HasForeignKey(c => c.ReviewNoticeId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ReviewComment>().HasOne(c => c.Author).WithMany().HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ReviewShare>().HasOne(s => s.Review).WithMany(r => r.Shares).HasForeignKey(s => s.ReviewId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ReviewShare>().HasOne(s => s.Customer).WithMany().HasForeignKey(s => s.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ReviewShare>().HasIndex(s => new { s.ReviewId, s.CustomerId });

        builder.Entity<AppNotification>().HasOne(n => n.Employee).WithMany().HasForeignKey(n => n.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<AppNotification>().HasOne(n => n.Comment).WithMany().HasForeignKey(n => n.CommentId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<ReportRecord>().HasOne(r => r.Review).WithMany(r => r.Reports).HasForeignKey(r => r.ReviewId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ReportRecord>().HasOne(r => r.GeneratedBy).WithMany().HasForeignKey(r => r.GeneratedById).OnDelete(DeleteBehavior.Restrict);
    }
}
