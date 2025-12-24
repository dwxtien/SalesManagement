// Sales.Web/Controllers/CategoryController.cs

using Microsoft.AspNetCore.Mvc;
using Sales.Core.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

public class CategoryController : Controller
{
    private readonly AppDbContext _context;

    public CategoryController(AppDbContext context)
    {
        _context = context;
    }

    // Phương thức Index sẽ xử lý yêu cầu từ liên kết Navbar
    public async Task<IActionResult> Index()
    {
        // Lấy tất cả danh mục từ DB
        var categories = await _context.Categories.ToListAsync();

        // Trả về View cùng với danh sách danh mục
        return View(categories);
    }
}