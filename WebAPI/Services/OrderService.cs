using Microsoft.EntityFrameworkCore;
using Shared.DTOs.Orders;
using WebAPI.Data;
using WebAPI.Entities;

namespace WebAPI.Services
{
    public class OrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderDto>> GetAllAsync() =>
            await _context.Orders
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    Id_Clients = o.Id_Clients,
                    ClientName = o.Client.Lastname + " " + o.Client.Firstname,
                    Id_Cashier = o.Id_Cashier,
                    CashierName = o.Cashier.Lastname + " " + o.Cashier.Firstname,
                    Date_Order = o.Date_Order,
                    Id_Product = o.Id_Product,
                    ProductName = o.Product.Name,
                    Amount = o.Amount,
                    Sum = o.Product.Sum * o.Amount
                })
                .ToListAsync();

        public async Task<OrderDto?> GetByIdAsync(int id) =>
            await _context.Orders
                .Where(o => o.Id == id)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    Id_Clients = o.Id_Clients,
                    ClientName = o.Client.Lastname + " " + o.Client.Firstname,
                    Id_Cashier = o.Id_Cashier,
                    CashierName = o.Cashier.Lastname + " " + o.Cashier.Firstname,
                    Date_Order = o.Date_Order,
                    Id_Product = o.Id_Product,
                    ProductName = o.Product.Name,
                    Amount = o.Amount,
                    Sum = o.Product.Sum * o.Amount
                })
                .FirstOrDefaultAsync();

        private static OrderDto ToDto(Order order, Client client, Cashier cashier, string productName, decimal productSum) => new()
        {
            Id = order.Id,
            Id_Clients = client.Id,
            ClientName = client.Lastname + " " + client.Firstname,
            Id_Cashier = cashier.Id,
            CashierName = cashier.Lastname + " " + cashier.Firstname,
            Date_Order = order.Date_Order,
            Id_Product = order.Id_Product,
            ProductName = productName,
            Amount = order.Amount,
            Sum = productSum * order.Amount
        };

        public async Task<ServiceResult<OrderDto>> CreateAsync(
           CreateOrderDto dto,
           int cashierId)
        {
            var client = await _context.Clients.FindAsync(dto.Id_Clients);
            if (client == null)
                return ServiceResult<OrderDto>.Fail(ServiceStatus.Invalid, "Клиент не найден");

            var cashier = await _context.Cashiers.FindAsync(cashierId);
            if (cashier == null)
                return ServiceResult<OrderDto>.Fail(ServiceStatus.Invalid, "Кассир не найден");

            var product = await _context.Products
                .Where(p => p.Id == dto.Id_Product)
                .Select(p => new { p.Id, p.Name, p.Sum })
                .FirstOrDefaultAsync();
            if (product == null)
                return ServiceResult<OrderDto>.Fail(ServiceStatus.Invalid, "Товар не найден");

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                int affectedRows = await _context.Products
                    .Where(p => p.Id == dto.Id_Product && p.Amount >= dto.Amount)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(p => p.Amount, p => p.Amount - dto.Amount));

                if (affectedRows == 0)
                {
                    await transaction.RollbackAsync();
                    return ServiceResult<OrderDto>.Fail(ServiceStatus.Conflict, "Недостаточно товара на складе");
                }

                var order = new Order
                {
                    Id_Clients = dto.Id_Clients,
                    Id_Cashier = cashierId,
                    Id_Product = dto.Id_Product,
                    Amount = dto.Amount
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return ServiceResult<OrderDto>.Ok(ToDto(order, client, cashier, product.Name, product.Sum));
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<ServiceResult<OrderDto>> UpdateAsync(int id, UpdateOrderDto dto)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return ServiceResult<OrderDto>.Fail(ServiceStatus.NotFound, "Заказ не найден");

            var client = await _context.Clients.FindAsync(dto.Id_Clients);
            if (client == null)
                return ServiceResult<OrderDto>.Fail(ServiceStatus.Invalid, "Клиент не найден");

            var cashier = await _context.Cashiers.FindAsync(dto.Id_Cashier);
            if (cashier == null)
                return ServiceResult<OrderDto>.Fail(ServiceStatus.Invalid, "Кассир не найден");

            var product = await _context.Products
                .Where(p => p.Id == dto.Id_Product)
                .Select(p => new { p.Id, p.Name, p.Sum })
                .FirstOrDefaultAsync();
            if (product == null)
                return ServiceResult<OrderDto>.Fail(ServiceStatus.Invalid, "Товар не найден");

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (order.Id_Product == dto.Id_Product)
                {
                    int difference = dto.Amount - order.Amount;

                    if (difference > 0)
                    {
                        int affectedRows = await _context.Products
                            .Where(p => p.Id == dto.Id_Product && p.Amount >= difference)
                            .ExecuteUpdateAsync(setters => setters
                                .SetProperty(p => p.Amount, p => p.Amount - difference));

                        if (affectedRows == 0)
                        {
                            await transaction.RollbackAsync();
                            return ServiceResult<OrderDto>.Fail(ServiceStatus.Conflict, "Недостаточно товара на складе");
                        }
                    }
                    else if (difference < 0)
                    {
                        await _context.Products
                            .Where(p => p.Id == dto.Id_Product)
                            .ExecuteUpdateAsync(setters => setters
                                .SetProperty(p => p.Amount, p => p.Amount - difference));
                    }
                }
                else
                {
                    await _context.Products
                        .Where(p => p.Id == order.Id_Product)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(p => p.Amount, p => p.Amount + order.Amount));

                    int affectedRows = await _context.Products
                        .Where(p => p.Id == dto.Id_Product && p.Amount >= dto.Amount)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(p => p.Amount, p => p.Amount - dto.Amount));

                    if (affectedRows == 0)
                    {
                        await transaction.RollbackAsync();
                        return ServiceResult<OrderDto>.Fail(ServiceStatus.Conflict, "Недостаточно товара на складе");
                    }
                }

                order.Id_Clients = dto.Id_Clients;
                order.Id_Cashier = dto.Id_Cashier;
                order.Id_Product = dto.Id_Product;
                order.Amount = dto.Amount;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return ServiceResult<OrderDto>.Ok(ToDto(order, client, cashier, product.Name, product.Sum));
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return ServiceResult.Fail(ServiceStatus.NotFound, "Заказ не найден");

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await _context.Products
                    .Where(p => p.Id == order.Id_Product)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(p => p.Amount, p => p.Amount + order.Amount));

                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return ServiceResult.Ok();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}