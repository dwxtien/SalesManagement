using System.Collections.Generic;
using System.Threading.Tasks;
using Sales.Core.Models;


namespace Sales.Core.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync(int page = 1, int pageSize = 20);
        Task<Product> GetByIdAsync(int id);
        Task<Product> AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}