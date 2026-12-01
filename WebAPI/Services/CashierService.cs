using Microsoft.EntityFrameworkCore;
using Shared.DTOs.Cashiers;
using WebAPI.Data;
using WebAPI.Entities;

namespace WebAPI.Services
{
    public class CashierService
    {
        private readonly AppDbContext _context;

        public CashierService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<CashierDto>> GetAllAsync()
        {
            return await _context.Cashiers
                .Select(c => new CashierDto
                {
                    Id = c.Id,
                    Lastname = c.Lastname,
                    Firstname = c.Firstname,
                    Surname = c.Surname,
                    Login = c.Login,
                    IdRole = c.IdRole,
                    RoleName = c.Role.Name
                })
                .ToListAsync();
        }
        public async Task<CashierDto?> GetByIdAsync(int id)
        {
            return await _context.Cashiers
                .Where(c => c.Id == id)
                .Select(c => new CashierDto
                {
                    Id = c.Id,
                    Lastname = c.Lastname,
                    Firstname = c.Firstname,
                    Surname = c.Surname,
                    Login = c.Login,
                    IdRole = c.IdRole,
                    RoleName = c.Role.Name
                })
                .FirstOrDefaultAsync();
        }
        public async Task<CashierCreateResult?> CreateAsync(CreateCashierDto dto)
        {
            bool loginExists = await _context.Cashiers
                .AnyAsync(c => c.Login == dto.Login);

            if (loginExists)
            {
                return new CashierCreateResult
                {
                    Status = CashierCreateStatus.LoginExists
                };
            }

            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.Id == dto.IdRole);

            if (role == null)
                return new CashierCreateResult
                {
                    Status = CashierCreateStatus.RoleNotFound
                };

            var cashier = new Cashier
            {
                Lastname = dto.Lastname,
                Firstname = dto.Firstname,
                Surname = dto.Surname,
                Login = dto.Login,
                IdRole = dto.IdRole
            };

            var passwordHasher = new Microsoft.AspNetCore.Identity.PasswordHasher<Cashier>();

            cashier.PasswordHash = passwordHasher.HashPassword(cashier, dto.Password);

            _context.Cashiers.Add(cashier);
            await _context.SaveChangesAsync();

            var cashierDto = new CashierDto
            {
                Id = cashier.Id,
                Lastname = cashier.Lastname,
                Firstname = cashier.Firstname,
                Surname = cashier.Surname,
                Login = cashier.Login,
                IdRole = cashier.IdRole,
                RoleName = role.Name
            };


            return new CashierCreateResult
            {
               Status = CashierCreateStatus.Created,
               Cashier = cashierDto

            };
        }
        public async Task<CashierUpdateResult> UpdateAsync(int id, UpdateCashierDto dto)
        {
            var cashier = await _context.Cashiers.FindAsync(id);

            if (cashier == null)
            {
                return new CashierUpdateResult
                {
                    Status = CashierUpdateStatus.NotFound
                };
            }

            bool loginExists = await _context.Cashiers
                .AnyAsync(c => c.Login == dto.Login && c.Id != id);

            if (loginExists)
            {
                return new CashierUpdateResult
                {
                    Status = CashierUpdateStatus.LoginExists
                };
            }

            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.Id == dto.IdRole);

            if (role == null)
            {
                return new CashierUpdateResult
                {
                    Status = CashierUpdateStatus.RoleNotFound
                };
            }

            cashier.Lastname = dto.Lastname;
            cashier.Firstname = dto.Firstname;
            cashier.Surname = dto.Surname;
            cashier.Login = dto.Login;
            cashier.IdRole = dto.IdRole;

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                var passwordHasher =
                    new Microsoft.AspNetCore.Identity.PasswordHasher<Cashier>();

                cashier.PasswordHash =
                    passwordHasher.HashPassword(cashier, dto.Password);
            }

            await _context.SaveChangesAsync();

            var cashierDto = new CashierDto
            {
                Id = cashier.Id,
                Lastname = cashier.Lastname,
                Firstname = cashier.Firstname,
                Surname = cashier.Surname,
                Login = cashier.Login,
                IdRole = cashier.IdRole,
                RoleName = role.Name
            };

            return new CashierUpdateResult
            {
                Status = CashierUpdateStatus.Updated,
                Cashier = cashierDto
            };
        }
        public async Task<CashierDeleteResult> DeleteAsync(int id)
        {
            var cashier = await _context.Cashiers.FindAsync(id);

            if (cashier == null)
                return CashierDeleteResult.NotFound;

            bool hasOrders = await _context.Orders
                .AnyAsync(o => o.Id_Cashier == id);

            if (hasOrders)
                return CashierDeleteResult.HasOrders;

            _context.Cashiers.Remove(cashier);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is MySqlConnector.MySqlException mysqlException &&
                mysqlException.Number == 1451)
            {
                return CashierDeleteResult.HasOrders;
            }

            return CashierDeleteResult.Deleted;
        }
    }
}
