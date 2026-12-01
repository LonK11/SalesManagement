using Microsoft.EntityFrameworkCore;
using Shared.DTOs.Auth;
using Shared.DTOs.Cashiers;
using WebAPI.Data;

namespace WebAPI.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasherService _passwordHasherService;
        private readonly TokenService _tokenService;

        public AuthService(
            AppDbContext context,
            PasswordHasherService passwordHasherService,
            TokenService tokenService)
        {
            _context = context;
            _passwordHasherService = passwordHasherService;
            _tokenService = tokenService;
        }
        public async Task<AuthResponseDto?> AuthenticateAsync(string login, string password)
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

            var token = _tokenService.GenerateToken(
                cashier.Id,
                cashier.Login,
                cashier.Role.Name);


            return new AuthResponseDto
            {
                Id = cashier.Id,
                Lastname = cashier.Lastname,
                Firstname = cashier.Firstname,
                Surname = cashier.Surname,
                Login = cashier.Login,
                IdRole = cashier.IdRole,
                RoleName = cashier.Role.Name,
                Token = token
            };
        }
    }
}