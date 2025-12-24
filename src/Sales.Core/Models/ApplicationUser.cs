using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Sales.Core.Models
{
    // Lớp này sẽ được dùng để lưu trữ hồ sơ người dùng trong DB
    public class ApplicationUser : IdentityUser
    {
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;
    }
}