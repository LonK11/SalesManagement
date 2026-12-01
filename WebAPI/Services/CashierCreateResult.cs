using Shared.DTOs.Cashiers;

namespace WebAPI.Services
{
    public enum CashierCreateStatus
    {
        Created,
        LoginExists,
        RoleNotFound
    }

    public class CashierCreateResult
    { 
        public CashierCreateStatus Status { get; set; }
        public CashierDto? Cashier { get; set; }
    }
}
