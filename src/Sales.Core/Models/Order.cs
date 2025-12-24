using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema; // Cần thiết cho các thuộc tính khóa ngoại hoặc ánh xạ

namespace Sales.Core.Models
{
    public class Order
    {
        public int Id { get; set; }

        // Thay thế CustomerName bằng CustomerId (Khóa ngoại) để liên kết với Identity User
        public string CustomerId { get; set; } // Mới
                                               // Bạn có thể giữ CustomerName nếu không dùng Identity, hoặc để lưu tên người nhận.

        // Thông tin Vận chuyển (Lấy từ ShippingInfo)
        public string ShippingAddress { get; set; } // Mới
        public string ShippingCity { get; set; }    // Mới
        public string PhoneNumber { get; set; }     // (Tùy chọn) Nên thêm SĐT người nhận
        public string RecipientName { get; set; }   // (Tùy chọn) Tên người nhận

        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }

        public string Status { get; set; } // Trạng thái đơn hàng: Pending, Shipped, Delivered, Cancelled (Mới)

        // Khóa ngoại tới User (nếu sử dụng IdentityUser)
        // [ForeignKey("CustomerId")]
        // public ApplicationUser Customer { get; set; } // Tùy chọn, nếu bạn dùng Identity

        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}