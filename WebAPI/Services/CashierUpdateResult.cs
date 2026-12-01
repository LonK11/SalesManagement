using Shared.DTOs.Cashiers;

namespace WebAPI.Services
{
    public enum CashierUpdateStatus
    {
        Updated,
        NotFound,
        LoginExists,
        RoleNotFound
    }

    public class CashierUpdateResult
    {
        public CashierUpdateStatus Status { get; set; }
        public CashierDto? Cashier { get; set; }
    }
}