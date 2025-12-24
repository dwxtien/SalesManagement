using Microsoft.AspNetCore.Mvc;
using Sales.Web.Extensions;
using Sales.Core.Models;
using Sales.Core.Services;

public class CartController : Controller
{
    private const string CartSessionKey = "Cart";
    private readonly IProductService _productService;

    // Giả định: Cart và CartItem đã được định nghĩa trong Sales.Core.Models
    // Giả định: HttpContext.Session.Get/Set<T> (Extensions) đã được định nghĩa

    public CartController(IProductService productService)
    {
        _productService = productService;
    }

    // Lấy giỏ hàng hiện tại từ Session (Nếu chưa có, tạo mới)
    private Cart GetCart()
    {
        return HttpContext.Session.Get<Cart>(CartSessionKey) ?? new Cart();
    }

    // Lưu giỏ hàng vào Session
    private void SaveCart(Cart cart)
    {
        HttpContext.Session.Set(CartSessionKey, cart);
    }

    // Hiển thị Giỏ hàng
    public IActionResult Index()
    {
        var cart = GetCart();
        return View(cart);
    }

    // Thêm sản phẩm vào Giỏ hàng (Đã thay thế logic AddToCart)
    public async Task<IActionResult> AddItem(int id)
    {
        int productId = id;
        int quantity = 1;

        var product = await _productService.GetProductByIdAsync(productId);

        if (product == null)
        {
            TempData["ErrorMessage"] = $"Sản phẩm không tồn tại.";
            return RedirectToAction("Index", "Home");
        }

        var cart = GetCart();
        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);

        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
            TempData["SuccessMessage"] = $"Đã cập nhật số lượng sản phẩm {product.Name}.";
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Price = product.Price,
                Quantity = quantity
            });
            TempData["SuccessMessage"] = $"Đã thêm {product.Name} vào giỏ hàng.";
        }

        SaveCart(cart);
        // Chuyển hướng về trang giỏ hàng (hoặc trang chủ nếu muốn tiếp tục mua sắm)
        return RedirectToAction(nameof(Index), "Cart");
    }

    // Xóa một mặt hàng khỏi Giỏ hàng
    public IActionResult RemoveItem(int productId)
    {
        var cart = GetCart();
        var itemToRemove = cart.Items.FirstOrDefault(i => i.ProductId == productId);

        if (itemToRemove != null)
        {
            cart.Items.Remove(itemToRemove);
            SaveCart(cart);
            TempData["InfoMessage"] = $"Đã xóa sản phẩm khỏi giỏ hàng.";
        }
        return RedirectToAction(nameof(Index));
    }
}