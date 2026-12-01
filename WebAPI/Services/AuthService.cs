using Microsoft.EntityFrameworkCore;
using Shared.DTOs.Cashiers;
using WebAPI.Data;

namespace WebAPI.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasherService _passwordHasherService;

        public AuthService(
            AppDbContext context,
            PasswordHasherService passwordHasherService)
        {
            _context = context;
            _passwordHasherService = passwordHasherService;
        }
        public async Task<CashierDto?> AuthenticateAsync(string login, string password)
        {
            var cashier = await _context.Cashiers
                .Include(c => c.Role)
                .FirstOrDefaultAsync(c => c.Login == login);

            if (cashier == null)
                return null;

            bool isPasswordValid = _passwordHasherService.VerifyPassword(
                cashier.PasswordHash,
                password);

            if (!isPasswordValid)
                return null;

            return new CashierDto
            {
                Id = cashier.Id,
                Lastname = cashier.Lastname,
                Firstname = cashier.Firstname,
                Surname = cashier.Surname,
                Login = cashier.Login,
                IdRole = cashier.IdRole,
                RoleName = cashier.Role.Name
            };
        }
    }
}