using System.ComponentModel.DataAnnotations;

namespace Sales.Core.Models
{
    public class ShippingInfo
    {
        [Required(ErrorMessage = "Tên người nhận là bắt buộc.")]
        public string RecipientName { get; set; }

        [Required(ErrorMessage = "Địa chỉ là bắt buộc.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Thành phố là bắt buộc.")]
        public string City { get; set; }

        [Required(ErrorMessage = "Số điện thoại là bắt buộc.")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string PhoneNumber { get; set; }
    }
}