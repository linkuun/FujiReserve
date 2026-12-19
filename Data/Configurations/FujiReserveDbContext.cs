using FujiReserve.Web.Models.Entities;
using FujiReserve.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FujiReserve.Web.Data;

public class FujiReserveDbContext : DbContext
{
    public FujiReserveDbContext(DbContextOptions<FujiReserveDbContext> options)
        : base(options) { }

    // ── DbSets ──────────────────────────────────────────────
    public DbSet<AppUser>         AppUsers         { get; set; }
    public DbSet<Table>           Tables           { get; set; }
    public DbSet<Booking>         Bookings         { get; set; }
    public DbSet<BookingTable>    BookingTables    { get; set; }
    public DbSet<MenuCategory>    MenuCategories   { get; set; }
    public DbSet<MenuItem>        MenuItems        { get; set; }
    public DbSet<RestaurantInfo>  RestaurantInfos  { get; set; }
    public DbSet<NotificationLog> NotificationLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── AppUser ─────────────────────────────────────────
        modelBuilder.Entity<AppUser>(e =>
        {
            e.HasKey(u => u.UserId);
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.FullName).HasMaxLength(100).IsRequired();
            e.Property(u => u.Username).HasMaxLength(50).IsRequired();
            e.Property(u => u.PasswordHash).HasMaxLength(255).IsRequired();
            e.Property(u => u.PhoneNumber).HasMaxLength(15);
            e.Property(u => u.Role)
             .HasConversion<string>()
             .HasMaxLength(10);
        });

        // ── Table ────────────────────────────────────────────
        modelBuilder.Entity<Table>(e =>
        {
            e.HasKey(t => t.TableId);
            e.HasIndex(t => t.TableName).IsUnique();
            e.Property(t => t.TableName).HasMaxLength(20).IsRequired();
            e.Property(t => t.Status)
             .HasConversion<string>()
             .HasMaxLength(15);
            e.ToTable("Table");
        });

        // ── Booking ──────────────────────────────────────────
        modelBuilder.Entity<Booking>(e =>
        {
            e.HasKey(b => b.BookingId);

            e.Property(b => b.GuestName).HasMaxLength(100).IsRequired();
            e.Property(b => b.GuestPhone).HasMaxLength(15).IsRequired();
            e.Property(b => b.GuestEmail).HasMaxLength(150);
            e.Property(b => b.Notes).HasMaxLength(500);
            e.Property(b => b.CancelReason).HasMaxLength(200);

            e.Property(b => b.Status)
             .HasConversion<string>()
             .HasMaxLength(12);

            e.Property(b => b.BookingType)
             .HasConversion<string>()
             .HasMaxLength(8);

            e.Property(b => b.EndTime).IsRequired();

            // FK: Booking → Table (primary table shortcut)
            e.HasOne(b => b.Table)
             .WithMany(t => t.Bookings)
             .HasForeignKey(b => b.TableId)
             .OnDelete(DeleteBehavior.Restrict);

            // FK: Booking → AppUser (nullable – guest checkout)
            e.HasOne(b => b.CreatedByUser)
             .WithMany(u => u.CreatedBookings)
             .HasForeignKey(b => b.CreatedByUserId)
             .OnDelete(DeleteBehavior.SetNull);

            // Indexes – theo Phase 3 design
            e.HasIndex(b => b.BookingTime);
            e.HasIndex(b => b.Status);
            e.HasIndex(b => b.GuestPhone);

            e.HasIndex(b => new { b.TableId, b.BookingTime, b.EndTime });
        });

        // ── BookingTable (junction) ──────────────────────────
        modelBuilder.Entity<BookingTable>(e =>
        {
            e.HasKey(bt => bt.BookingTableId);

            e.HasIndex(bt => new { bt.BookingId, bt.TableId }).IsUnique();

            e.HasOne(bt => bt.Booking)
             .WithMany(b => b.BookingTables)
             .HasForeignKey(bt => bt.BookingId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(bt => bt.Table)
             .WithMany(t => t.BookingTables)
             .HasForeignKey(bt => bt.TableId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── MenuCategory ─────────────────────────────────────
        modelBuilder.Entity<MenuCategory>(e =>
        {
            e.HasKey(c => c.CategoryId);
            e.HasIndex(c => c.CategoryName).IsUnique();
            e.Property(c => c.CategoryName).HasMaxLength(100).IsRequired();
        });

        // ── MenuItem ─────────────────────────────────────────
        modelBuilder.Entity<MenuItem>(e =>
        {
            e.HasKey(m => m.MenuItemId);
            e.Property(m => m.Name).HasMaxLength(100).IsRequired();
            e.Property(m => m.Description).HasMaxLength(500);
            e.Property(m => m.Price).HasColumnType("decimal(10,2)");
            e.Property(m => m.ImageUrl).HasMaxLength(300);

            e.HasOne(m => m.Category)
             .WithMany(c => c.MenuItems)
             .HasForeignKey(m => m.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(m => new { m.CategoryId, m.SortOrder });
        });

        // ── RestaurantInfo (singleton) ───────────────────────
        modelBuilder.Entity<RestaurantInfo>(e =>
        {
            e.HasKey(r => r.InfoId);
            e.Property(r => r.RestaurantName).HasMaxLength(100).IsRequired();
            e.Property(r => r.Address).HasMaxLength(300).IsRequired();
            e.Property(r => r.Phone).HasMaxLength(15).IsRequired();
            e.Property(r => r.Description).HasMaxLength(1000);
            e.Property(r => r.LogoUrl).HasMaxLength(300);
            e.Property(r => r.BannerUrl).HasMaxLength(300);
        });

        // ── NotificationLog ──────────────────────────────────
        modelBuilder.Entity<NotificationLog>(e =>
        {
            e.HasKey(n => n.LogId);
            e.Property(n => n.Channel).HasMaxLength(5).IsRequired();
            e.Property(n => n.NotifType).HasMaxLength(8).IsRequired();
            e.Property(n => n.Recipient).HasMaxLength(150).IsRequired();
            e.Property(n => n.Status).HasMaxLength(8).IsRequired();
            e.Property(n => n.ErrorMessage).HasMaxLength(500);

            e.HasOne(n => n.Booking)
             .WithMany(b => b.NotificationLogs)
             .HasForeignKey(n => n.BookingId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(n => new { n.BookingId, n.NotifType, n.Channel });
        });

        // ── Seed Data ────────────────────────────────────────
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Singleton restaurant info
        modelBuilder.Entity<RestaurantInfo>().HasData(new RestaurantInfo
        {
            InfoId          = 1,
            RestaurantName  = "Fuji Restaurant",
            Address         = "123 Nguyễn Huệ, Quận 1, TP.HCM",
            Phone           = "02812345678",
            Description     = "Nhà hàng Sushi & Sashimi phong cách Nhật Bản.",
            OpenTime        = new TimeOnly(8, 0),
            CloseTime       = new TimeOnly(23, 0),
            UpdatedAt       = new DateTime(2025, 1, 1)
        });

        // Default Manager account – password: Admin@123
        // Hash được tạo bằng BCrypt.Net, rounds=12
        modelBuilder.Entity<AppUser>().HasData(new AppUser
        {
            UserId       = 1,
            FullName     = "Restaurant Manager",
            Username     = "admin",
            PasswordHash = "$2a$12$6QDr.VEjEuETn3wwZ1X22.AJMIhM/X.4Zb8C6BTQGSnGs/rp5dzjS",
            Role         = UserRole.Manager,
            IsActive     = true,
            CreatedAt    = new DateTime(2025, 1, 1)
        });

        modelBuilder.Entity<AppUser>().HasData(new AppUser
        {
            UserId       = 2,
            FullName     = "Nhân viên lễ tân",
            Username     = "staff01",
            PasswordHash = "$2a$12$Jk1Q0DfOeNTBW/Hho6VL7uzt9z79eKHwpTS094oktNyOIIoRZZGBa",
            Role         = UserRole.Staff,
            IsActive     = true,
            CreatedAt    = new DateTime(2025, 1, 1)
        });

        // Menu categories
        modelBuilder.Entity<MenuCategory>().HasData(
            new MenuCategory { CategoryId = 1, CategoryName = "Khai vị",     SortOrder = 1 },
            new MenuCategory { CategoryId = 2, CategoryName = "Sushi",       SortOrder = 2 },
            new MenuCategory { CategoryId = 3, CategoryName = "Sashimi",     SortOrder = 3 },
            new MenuCategory { CategoryId = 4, CategoryName = "Maki & Roll", SortOrder = 4 },
            new MenuCategory { CategoryId = 5, CategoryName = "Món nóng",    SortOrder = 5 },
            new MenuCategory { CategoryId = 6, CategoryName = "Tráng miệng", SortOrder = 6 },
            new MenuCategory { CategoryId = 7, CategoryName = "Đồ uống",     SortOrder = 7 }
        );

        // Tables – 32 bàn, 2 tầng (Phase 1: 20 đôi, 8 bốn, 2 sáu, 2 tám)
        var tables = new List<Table>();
        int id = 1;
        foreach (int floor in new[] { 1, 2 })
        {
            for (int i = 1; i <= 10; i++)
                tables.Add(new Table
                {
                    TableId   = id++,
                    TableName = $"T{floor}-D{i:00}",
                    Capacity  = 2,
                    Floor     = floor,
                    Status    = TableStatus.Available,
                    IsActive  = true
                });

            for (int i = 1; i <= 4; i++)
                tables.Add(new Table
                {
                    TableId   = id++,
                    TableName = $"T{floor}-F{i}",
                    Capacity  = 4,
                    Floor     = floor,
                    Status    = TableStatus.Available,
                    IsActive  = true
                });

            tables.Add(new Table
            {
                TableId   = id++,
                TableName = $"T{floor}-S1",
                Capacity  = 6,
                Floor     = floor,
                Status    = TableStatus.Available,
                IsActive  = true
            });

            tables.Add(new Table
            {
                TableId   = id++,
                TableName = $"T{floor}-E1",
                Capacity  = 8,
                Floor     = floor,
                Status    = TableStatus.Available,
                IsActive  = true
            });
        }
        modelBuilder.Entity<Table>().HasData(tables);
    }
}