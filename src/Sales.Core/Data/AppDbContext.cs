using Microsoft.EntityFrameworkCore;
using Sales.Core.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // Cần thêm using này

namespace Sales.Core.Data
{
    // Kế thừa từ IdentityDbContext và chỉ định ApplicationUser là kiểu User
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Các DbSet khác vẫn giữ nguyên
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // RẤT QUAN TRỌNG: Phải gọi base.OnModelCreating để Identity hoạt động
            base.OnModelCreating(modelBuilder);

            // Cấu hình tên bảng số ít cho các mô hình của bạn
            modelBuilder.Entity<Product>().ToTable("Product");
            modelBuilder.Entity<Category>().ToTable("Category");
            modelBuilder.Entity<Order>().ToTable("Order");
            modelBuilder.Entity<OrderDetail>().ToTable("OrderDetail");
        }
    }
}