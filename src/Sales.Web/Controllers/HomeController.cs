// Sales.Web/Controllers/HomeController.cs (Phiên bản đã sửa)

using Microsoft.AspNetCore.Mvc;
using Sales.Core.Data;
using Sales.Web.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq; // Cần thiết cho các lệnh Where() và AsQueryable()

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? categoryId, string? searchString) // Thêm tham số categoryId
    {
        // 1. Khởi tạo truy vấn (Query)
        // Bắt đầu với truy vấn cơ sở, bao gồm cả Category
        var query = _context.Products.Include(p => p.Category).AsQueryable();

        // 2. Lọc nếu có categoryId được truyền vào
        if (categoryId.HasValue && categoryId.Value > 0)
        {
            // Thêm điều kiện WHERE để lọc sản phẩm theo CategoryId
            query = query.Where(p => p.CategoryId == categoryId.Value);
            ViewData["CurrentCategoryId"] = categoryId.Value;
  
        }
        if (!string.IsNullOrEmpty(searchString))
        {
            // Lọc sản phẩm có chứa chuỗi tìm kiếm (sử dụng ToLower để tìm kiếm không phân biệt chữ hoa/thường)
            string search = searchString.ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(search) ||
                                     p.Category.Name.ToLower().Contains(search)); // Thêm tìm kiếm theo Description (Tùy chọn)

            // Lưu lại chuỗi tìm kiếm để hiển thị lại trên Navbar
            ViewData["CurrentSearchString"] = searchString;
        }
        // 3. Thực hiện truy vấn và tải vào bộ nhớ
        var productsFromDb = await query.ToListAsync();

        // 4. Ánh xạ sang View Model (Giữ nguyên logic ánh xạ đã sửa)
        var viewModel = productsFromDb.Select(p => new ProductViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            // SỬ DỤNG TOÁN TỬ ?? ĐỂ ĐẢM BẢO KHÔNG CÓ GIÁ TRỊ NULL
            ImageUrl = p.ImageUrl ?? "",
            CategoryName = p.Category?.Name ?? "N/A"
        }).ToList();

        return View(viewModel);
    }
}