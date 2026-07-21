using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NurseryLink.Domain.Entities;

namespace NurseryLink.Infrastructure.Data;

public class NurseryLinkDbContext : IdentityDbContext<Account, IdentityRole<int>, int>
{
    public NurseryLinkDbContext(DbContextOptions<NurseryLinkDbContext> options)
        : base(options)
    {
    }

    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Parent> Parents => Set<Parent>();
    public DbSet<Class> Classes => Set<Class>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<StudentParent> StudentParents => Set<StudentParent>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<MealLog> MealLogs => Set<MealLog>();
    public DbSet<ToiletLog> ToiletLogs => Set<ToiletLog>();
    public DbSet<TemperatureCheck> TemperatureChecks => Set<TemperatureCheck>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationReceiver> NotificationReceivers => Set<NotificationReceiver>();
    public DbSet<Privilege> Privileges => Set<Privilege>();
    public DbSet<AccountPrivilege> AccountPrivileges => Set<AccountPrivilege>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);  

        // ===================== Account =====================
        modelBuilder.Entity<Account>(entity =>
        {
            entity.Property(a => a.Name).IsRequired().HasMaxLength(150);
        });

        // ===================== Admin =====================
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(a => a.AdminId);

            entity.HasOne(a => a.Account)
                .WithOne(acc => acc.Admin)
                .HasForeignKey<Admin>(a => a.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(a => a.AccountId).IsUnique();

            entity.HasOne(a => a.CreatedByAdmin)
                .WithMany()
                .HasForeignKey(a => a.CreatedByAdminId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);
        });

        // ===================== Teacher =====================
        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(t => t.TeacherId);

            entity.HasOne(t => t.Account)
                .WithOne(acc => acc.Teacher)
                .HasForeignKey<Teacher>(t => t.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(t => t.AccountId).IsUnique();
        });

        // ===================== Parent =====================
        modelBuilder.Entity<Parent>(entity =>
        {
            entity.HasKey(p => p.ParentId);

            entity.HasOne(p => p.Account)
                .WithOne(acc => acc.Parent)
                .HasForeignKey<Parent>(p => p.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(p => p.AccountId).IsUnique();
        });

        // ===================== Class =====================
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(c => c.ClassId);
            entity.Property(c => c.ClassName).IsRequired().HasMaxLength(100);

            entity.HasOne(c => c.Teacher)
                .WithMany(t => t.Classes)
                .HasForeignKey(c => c.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ===================== Student =====================
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(s => s.StudentId);
            entity.Property(s => s.FullName).IsRequired().HasMaxLength(150);
            entity.Property(s => s.StudentCode).IsRequired().HasMaxLength(30);

            entity.HasIndex(s => s.StudentCode).IsUnique();

            entity.HasOne(s => s.Class)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.ClassId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ===================== StudentParent (Junction) =====================
        modelBuilder.Entity<StudentParent>(entity =>
        {
            entity.HasKey(sp => new { sp.StudentId, sp.ParentId });

            entity.HasOne(sp => sp.Student)
                .WithMany(s => s.StudentParents)
                .HasForeignKey(sp => sp.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(sp => sp.Parent)
                .WithMany(p => p.StudentParents)
                .HasForeignKey(sp => sp.ParentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ===================== ActivityLog =====================
        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.HasKey(a => a.ActivityLogId);
            entity.Property(a => a.Type).IsRequired().HasConversion<string>().HasMaxLength(20);

            entity.HasOne(a => a.CreatedByAccount)
                .WithMany(acc => acc.CreatedActivityLogs)
                .HasForeignKey(a => a.CreatedByAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ===================== MealLog =====================
        modelBuilder.Entity<MealLog>(entity =>
        {
            entity.HasKey(m => m.MealLogId);
            entity.Property(m => m.MealType).IsRequired().HasConversion<string>().HasMaxLength(20);
            entity.Property(m => m.EatingStatus).IsRequired().HasConversion<string>().HasMaxLength(20);

            entity.HasOne(m => m.ActivityLog)
                .WithOne(a => a.MealLog)
                .HasForeignKey<MealLog>(m => m.ActivityLogId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(m => m.ActivityLogId).IsUnique();

            entity.HasOne(m => m.Student)
                .WithMany(s => s.MealLogs)
                .HasForeignKey(m => m.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ===================== ToiletLog =====================
        modelBuilder.Entity<ToiletLog>(entity =>
        {
            entity.HasKey(t => t.ToiletLogId);
            entity.Property(t => t.VisitType).IsRequired().HasConversion<string>().HasMaxLength(20);
            entity.Property(t => t.Note).HasMaxLength(500);

            entity.HasOne(t => t.ActivityLog)
                .WithOne(a => a.ToiletLog)
                .HasForeignKey<ToiletLog>(t => t.ActivityLogId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(t => t.ActivityLogId).IsUnique();

            entity.HasOne(t => t.Student)
                .WithMany(s => s.ToiletLogs)
                .HasForeignKey(t => t.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ===================== TemperatureCheck =====================
        modelBuilder.Entity<TemperatureCheck>(entity =>
        {
            entity.HasKey(t => t.TemperatureCheckId);
            entity.Property(t => t.Value).IsRequired().HasColumnType("decimal(4,1)");
            entity.Property(t => t.Note).HasMaxLength(500);

            entity.HasOne(t => t.ActivityLog)
                .WithOne(a => a.TemperatureCheck)
                .HasForeignKey<TemperatureCheck>(t => t.ActivityLogId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(t => t.ActivityLogId).IsUnique();

            entity.HasOne(t => t.Student)
                .WithMany(s => s.TemperatureChecks)
                .HasForeignKey(t => t.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ===================== Notification =====================
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(n => n.NotificationId);
            entity.Property(n => n.Title).IsRequired().HasMaxLength(150);
            entity.Property(n => n.Message).IsRequired().HasMaxLength(1000);
            entity.Property(n => n.Type).IsRequired().HasConversion<string>().HasMaxLength(20);

            entity.HasOne(n => n.CreatedByAccount)
                .WithMany(acc => acc.CreatedNotifications)
                .HasForeignKey(n => n.CreatedByAccountId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);
        });

        // ===================== NotificationReceiver (Junction) =====================
        modelBuilder.Entity<NotificationReceiver>(entity =>
        {
            entity.HasKey(nr => nr.NotificationReceiverId);

            entity.HasOne(nr => nr.Notification)
                .WithMany(n => n.Receivers)
                .HasForeignKey(nr => nr.NotificationId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(nr => nr.ReceiverAccount)
                .WithMany(acc => acc.ReceivedNotifications)
                .HasForeignKey(nr => nr.ReceiverAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ===================== Privilege =====================
        modelBuilder.Entity<Privilege>(entity =>
        {
            entity.HasKey(p => p.PrivilegeId);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
        });

        // ===================== AccountPrivilege (Junction) =====================
        modelBuilder.Entity<AccountPrivilege>(entity =>
        {
            entity.HasKey(ap => new { ap.PrivilegeId, ap.AccountId });

            entity.HasOne(ap => ap.Privilege)
                .WithMany(p => p.AccountPrivileges)
                .HasForeignKey(ap => ap.PrivilegeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ap => ap.Account)
                .WithMany(acc => acc.AccountPrivileges)
                .HasForeignKey(ap => ap.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}