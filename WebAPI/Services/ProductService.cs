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

        private static ProductDto ToDto(Product p) => new()
        {
            Id = p.Id,
            Name = p.Name,
            Amount = p.Amount,
            Sum = p.Sum,
            Photo = p.Photo,
            Description = p.Description
        };

        public async Task<List<ProductDto>> GetAllAsync() =>
            await _context.Products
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

        public async Task<ProductDto?> GetByIdAsync(int id) =>
            await _context.Products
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

        public async Task<ServiceResult<ProductDto>> CreateAsync(CreateProductDto dto)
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

            return ServiceResult<ProductDto>.Ok(ToDto(product));
        }

        public async Task<ServiceResult<ProductDto>> UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return ServiceResult<ProductDto>.Fail(ServiceStatus.NotFound, "Товар не найден");

            product.Name = dto.Name;
            product.Amount = dto.Amount;
            product.Sum = dto.Sum;
            product.Description = dto.Description;

            if (dto.Photo != null && dto.Photo.Length > 0)
                product.Photo = dto.Photo;

            await _context.SaveChangesAsync();

            return ServiceResult<ProductDto>.Ok(ToDto(product));
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return ServiceResult.Fail(ServiceStatus.NotFound, "Товар не найден");

            if (await _context.Orders.AnyAsync(o => o.Id_Product == id))
                return ServiceResult.Fail(ServiceStatus.Conflict, "Товар используется в заказах");

            _context.Products.Remove(product);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is MySqlException { Number: 1451 })
            {
                return ServiceResult.Fail(ServiceStatus.Conflict, "Товар используется в заказах");
            }

            return ServiceResult.Ok();
        }
    }
}