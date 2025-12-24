// Sales.Core/Data/DbInitializer.cs (Tạo tệp mới)
using Sales.Core.Models;

namespace Sales.Core.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // Kiểm tra xem đã có dữ liệu chưa
            if (context.Products.Any())
            {
                return;   // DB đã được seed
            }

            var categories = new Category[]
            {
                new Category { Name = "Electronics", Description = "Thiết bị điện tử" },
                new Category { Name = "Books", Description = "Sách và tài liệu" }
            };

            context.Categories.AddRange(categories);
            context.SaveChanges();

            var products = new Product[]
            {
                new Product { Name = "Laptop X1", Price = 1500.00m, Quantity = 10, ImageUrl = "/images/laptop.jpg", CategoryId = categories.Single(c => c.Name == "Electronics").Id },
                new Product { Name = "The Great Gatsby", Price = 15.50m, Quantity = 50, ImageUrl = "/images/book.jpg", CategoryId = categories.Single(c => c.Name == "Books").Id },
                // Thêm sản phẩm khác...
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}