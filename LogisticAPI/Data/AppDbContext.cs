using LogisticsAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LogisticsAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<AddressBook> AddressBooks { get; set; }
        public DbSet<UserProduct> UserProducts { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Province> Provinces { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<ShippingRate> ShippingRates { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderLog> OrderLogs { get; set; }
        public DbSet<ShipperAssignment> ShipperAssignments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- 1. CẤU HÌNH LIÊN KẾT NGƯỜI DÙNG TRONG ORDER (CREATOR/UPDATER/DELETER) ---
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Creator)
                .WithMany()
                .HasForeignKey(o => o.CreatedBy)
                .OnDelete(DeleteBehavior.NoAction); // Tránh lỗi vòng lặp xóa

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Updater)
                .WithMany()
                .HasForeignKey(o => o.UpdatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Deleter)
                .WithMany()
                .HasForeignKey(o => o.DeletedBy)
                .OnDelete(DeleteBehavior.NoAction);


            // --- 2. CẤU HÌNH ORDER DISTRICT (FIX LỖI 1785) ---
            modelBuilder.Entity<Order>()
                .HasOne(o => o.SenderDistrict)
                .WithMany()
                .HasForeignKey(o => o.SenderDistrictId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.ReceiverDistrict)
                .WithMany()
                .HasForeignKey(o => o.ReceiverDistrictId)
                .OnDelete(DeleteBehavior.NoAction);


            // --- 3. CẤU HÌNH SHIPPING RATE ---
            modelBuilder.Entity<ShippingRate>()
                .HasOne(r => r.FromProvince)
                .WithMany()
                .HasForeignKey(r => r.FromProvinceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ShippingRate>()
                .HasOne(r => r.ToProvince)
                .WithMany()
                .HasForeignKey(r => r.ToProvinceId)
                .OnDelete(DeleteBehavior.Restrict);


            // --- 4. CẤU HÌNH ADDRESS BOOK ---
            modelBuilder.Entity<AddressBook>()
                .HasOne(a => a.District)
                .WithMany()
                .HasForeignKey(a => a.DistrictId)
                .OnDelete(DeleteBehavior.NoAction);


            // --- 5. CẤU HÌNH SHIPPER ASSIGNMENT ---
            modelBuilder.Entity<ShipperAssignment>()
                .HasOne(sa => sa.Order)
                .WithMany(o => o.Assignments)
                .HasForeignKey(sa => sa.OrderId);

            modelBuilder.Entity<ShipperAssignment>()
                .HasOne(sa => sa.Shipper)
                .WithMany(u => u.Assignments)
                .HasForeignKey(sa => sa.ShipperId)
                .OnDelete(DeleteBehavior.Restrict);


            // --- 6. FIX WARNING DECIMAL ---
            modelBuilder.Entity<Order>().Property(o => o.COD).HasPrecision(18, 2);
            modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<OrderItem>().Property(i => i.Value).HasPrecision(18, 2);
            modelBuilder.Entity<ShippingRate>().Property(r => r.BasePrice).HasPrecision(18, 2);
            modelBuilder.Entity<ShippingRate>().Property(r => r.PricePerKg).HasPrecision(18, 2);
            modelBuilder.Entity<UserProduct>().Property(up => up.DefaultValue).HasPrecision(18, 2);
        }
    }
}