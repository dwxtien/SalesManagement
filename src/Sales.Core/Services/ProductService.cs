using Microsoft.EntityFrameworkCore;
using Sales.Core.Data;
using Sales.Core.DTOs;
using Sales.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sales.Core.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        public ProductService(AppDbContext context) { _context = context; }

        public async Task<IEnumerable<Product>> GetAllAsync(int page, int pageSize)
        {
            return await _context.Products.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id) => await _context.Products.FindAsync(id);

        public async Task<Product> CreateAsync(ProductDto dto)
        {
            var product = new Product { Name = dto.Name, Price = dto.Price, CategoryId = dto.CategoryId };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task UpdateAsync(int id, ProductDto dto)
        {
            var p = await _context.Products.FindAsync(id);
            if (p != null)
            {
                p.Name = dto.Name;
                p.Price = dto.Price;
                p.CategoryId = dto.CategoryId;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var p = await _context.Products.FindAsync(id);
            if (p != null)
            {
                _context.Products.Remove(p);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<Product> GetProductByIdAsync(int id)
        {
            // Lấy sản phẩm từ database
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
