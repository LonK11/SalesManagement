using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using Shared.DTOs.Products;
using WebAPI.Data;
using WebAPI.Entities;

namespace WebAPI.Services
{
    public class ProductService
    {
        private readonly AppDbContext _context;
        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            return await _context.Products
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Amount = p.Amount,
                    Sum = p.Sum,
                    Photo = p.Photo,
                    Description = p.Description
                })
                .ToListAsync();
        }
        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Amount = p.Amount,
                    Sum = p.Sum,
                    Photo = p.Photo,
                    Description = p.Description
                })
                .FirstOrDefaultAsync();
        }
        public async Task<ProductDto?> CreateAsymc(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Amount = dto.Amount,
                Sum = dto.Sum,
                Photo = dto.Photo,
                Description = dto.Description
            };

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Amount = product.Amount,
                Sum = product.Sum,
                Photo = product.Photo,
                Description = product.Description
            };
        }
        public async Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return null;

            product.Name = dto.Name;
            product.Amount = dto.Amount;
            product.Sum = dto.Sum;
            product.Photo = dto.Photo;
            product.Description = dto.Description;

            await _context.SaveChangesAsync();

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Amount = product.Amount,
                Sum = product.Sum,
                Photo = product.Photo,
                Description = product.Description
            };
        }
        public async Task<ProductDeleteResult> DeleteAsync(int id)
        {
            var product = await _context.Products
                .FindAsync(id);

            if (product == null)
                return ProductDeleteResult.NotFound;

            bool isUsedInOrders = await _context.Orders
               .AnyAsync(o => o.Id_Product == id);

            if (isUsedInOrders)
                return ProductDeleteResult.HasOrders;

            _context.Products.Remove(product);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex) when(
                ex.InnerException is MySqlException mysqlException &&
                mysqlException.Number == 1451)
            {
                return ProductDeleteResult.HasOrders;
            }

            return ProductDeleteResult.Deleted;
        }
    }
}
