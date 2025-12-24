// Sales.Web/ViewComponents/CategorySidebarViewComponent.cs

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sales.Core.Data;
using System.Linq;
using System.Threading.Tasks;

public class CategorySidebarViewComponent : ViewComponent
{
    private readonly AppDbContext _context;

    public CategorySidebarViewComponent(AppDbContext context)
    {
        _context = context;
    }

    // Phương thức InvokeAsync sẽ được gọi để render component
    public async Task<IViewComponentResult> InvokeAsync()
    {
        // Lấy tất cả danh mục từ cơ sở dữ liệu
        var categories = await _context.Categories
                                       .OrderBy(c => c.Name)
                                       .ToListAsync();

        // Trả về danh sách này cho View (default.cshtml)
        return View(categories);
    }
}