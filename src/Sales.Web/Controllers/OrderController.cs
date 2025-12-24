using Microsoft.AspNetCore.Mvc;
using Sales.Core.Services;
using Sales.Web.Extensions;
using Sales.Core.Models;

public class OrderController : Controller
{
    private readonly OrderService _orderService;
    private const string CartSessionKey = "Cart";

    public OrderController(OrderService orderService)
    {
        _orderService = orderService;
    }

    // 1. GET: Hiển thị Form Thanh toán
    public IActionResult Checkout()
    {
        var cart = HttpContext.Session.Get<Cart>(CartSessionKey);
        if (cart == null || !cart.Items.Any())
        {
            // Nếu giỏ hàng trống, chuyển hướng về trang giỏ hàng
            return RedirectToAction("Index", "Cart");
        }

        // Tải thông tin người dùng nếu đã đăng nhập (Giả sử)
        var model = new ShippingInfo();
        // Nếu đã sử dụng Identity, bạn có thể điền trước thông tin từ hồ sơ người dùng

        return View(model);
    }

    // 2. POST: Xử lý Đặt hàng
    [HttpPost]
    public IActionResult PlaceOrder(ShippingInfo shippingInfo)
    {
        if (!ModelState.IsValid)
        {
            // Nếu Validation thất bại, hiển thị lại form
            return View("Checkout", shippingInfo);
        }

        var cart = HttpContext.Session.Get<Cart>(CartSessionKey);
        if (cart == null || !cart.Items.Any())
        {
            return RedirectToAction("Index", "Cart");
        }

        // Lấy User ID (Nếu sử dụng Identity, dùng User.FindFirst(ClaimTypes.NameIdentifier)?.Value)
        // Hiện tại dùng giá trị giả định:
        string customerId = User.Identity.IsAuthenticated ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value : "GuestUser123";

        try
        {
            // Gọi OrderService để lưu đơn hàng vào DB
            int orderId = _orderService.PlaceOrder(cart, customerId, shippingInfo);

            // Xóa giỏ hàng khỏi Session
            HttpContext.Session.Remove(CartSessionKey);

            // Chuyển hướng đến trang Xác nhận Đơn hàng
            return RedirectToAction("Confirmation", new { id = orderId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View("Checkout", shippingInfo);
        }
    }

    // 3. GET: Trang Xác nhận Đơn hàng
    public IActionResult Confirmation(int id)
    {
        // Bạn nên lấy Order từ DB để hiển thị chi tiết ở đây
        ViewBag.OrderId = id;
        return View();
    }
}