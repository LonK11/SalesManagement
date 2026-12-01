using Microsoft.AspNetCore.Identity;
using WebAPI.Entities;

namespace WebAPI.Services
{
    public class PasswordHasherService
    {
        private readonly PasswordHasher<Cashier> _passwordHasher;

        public PasswordHasherService()
        {
            _passwordHasher = new PasswordHasher<Cashier>();
        }

        public string HashPassword(string password)
        {
            var cashier = new Cashier();

            return _passwordHasher.HashPassword(cashier, password);
        }

        public bool VerifyPassword(string hashedPassword, string password)
        {
            var cashier = new Cashier();

            var result = _passwordHasher.VerifyHashedPassword(
                cashier,
                hashedPassword,
                password);

            return result != PasswordVerificationResult.Failed;
        }
    }
}