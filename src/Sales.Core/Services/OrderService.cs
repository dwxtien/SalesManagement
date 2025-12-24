using Sales.Core.Data;
using Sales.Core.Models;
using Sales.Core.Models; // Cần tham chiếu đến Sales.Web.Models để sử dụng Cart

namespace Sales.Core.Services
{
    public class OrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        // Tạo đơn hàng từ giỏ hàng và thông tin khách hàng
        public int PlaceOrder(Cart cart, string customerId, ShippingInfo shippingInfo)
        {
            if (!cart.Items.Any())
            {
                throw new InvalidOperationException("Giỏ hàng trống, không thể tạo đơn hàng.");
            }

            // 1. Tạo bản ghi Order chính
            var order = new Order
            {
                CustomerId = customerId, // ID người dùng hiện tại
                OrderDate = DateTime.UtcNow,
                TotalAmount = cart.GrandTotal,
                ShippingAddress = shippingInfo.Address,
                ShippingCity = shippingInfo.City,
                Status = "Pending" // Trạng thái đơn hàng
            };

            _context.Orders.Add(order);
            _context.SaveChanges(); // Lưu để có Order.Id

            // 2. Tạo các bản ghi OrderDetail
            foreach (var item in cart.Items)
            {
                var detail = new OrderDetail
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price // Lưu giá tại thời điểm đặt hàng
                };
                _context.OrderDetails.Add(detail);
            }

            _context.SaveChanges(); // Lưu các chi tiết đơn hàng

            return order.Id;
        }
    }
}