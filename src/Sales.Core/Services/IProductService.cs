using Sales.Core.DTOs;
using Sales.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sales.Core.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync(int page, int pageSize);
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(ProductDto dto);
        Task UpdateAsync(int id, ProductDto dto);
        Task DeleteAsync(int id);
        Task<Product> GetProductByIdAsync(int id);
    }
}
