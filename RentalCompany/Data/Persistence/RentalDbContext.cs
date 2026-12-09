using Data.Authentication;
using Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Data.Persistence;

internal sealed class RentalDbContext(DbContextOptions<RentalDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<EquipmentCategory> EquipmentCategories => Set<EquipmentCategory>();
    public DbSet<EquipmentModel> EquipmentModels => Set<EquipmentModel>();
    public DbSet<EquipmentUnit> EquipmentUnits => Set<EquipmentUnit>();
    public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();
    public DbSet<RentalOrder> RentalOrders => Set<RentalOrder>();
    public DbSet<RentalOrderItem> RentalOrderItems => Set<RentalOrderItem>();
    public DbSet<ReturnInspection> ReturnInspections => Set<ReturnInspection>();
    public DbSet<MaintenanceRecord> MaintenanceRecords => Set<MaintenanceRecord>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<UserSession>(entity =>
        {
            entity.HasKey(session => session.Id);
            entity.Property(session => session.Id).HasMaxLength(32);
            entity.Property(session => session.UserId).IsRequired();
            entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(session => session.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(session => session.ExpiresAt);
            entity.ToTable("UserSessions", table => table.HasCheckConstraint("CK_UserSessions_Period", "\"ExpiresAt\" > \"CreatedAt\""));
        });
        builder.Entity<EquipmentModel>()
            .ToTable("EquipmentModels", table => table.HasCheckConstraint("CK_EquipmentModels_DailyRate", "\"DailyRate\" > 0"));
        builder.Entity<RentalOrder>()
            .ToTable("RentalOrders", table => table.HasCheckConstraint("CK_RentalOrders_Period", "\"EndDate\" >= \"StartDate\""));
        builder.Entity<RentalOrderItem>()
            .ToTable("RentalOrderItems", table => table.HasCheckConstraint("CK_RentalOrderItems_DailyRate", "\"DailyRate\" > 0"));
        builder.Entity<ReturnInspection>()
            .ToTable("ReturnInspections", table => table.HasCheckConstraint("CK_ReturnInspections_DamageCharge", "\"DamageCharge\" >= 0"));
        builder.Entity<MaintenanceRecord>()
            .ToTable("MaintenanceRecords", table => table.HasCheckConstraint("CK_MaintenanceRecords_Period", "\"EndDate\" IS NULL OR \"EndDate\" >= \"StartDate\""));
        builder.Entity<Payment>()
            .ToTable("Payments", table => table.HasCheckConstraint("CK_Payments_Amount", "\"Amount\" > 0"));
    }
}
