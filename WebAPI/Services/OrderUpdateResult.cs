using Shared.DTOs.Orders;

namespace WebAPI.Services
{
    public enum OrderUpdateStatus
    {
        Updated,
        NotFound,
        ClientNotFound,
        CashierNotFound,
        ProductNotFound,
        InsufficientStock
    }

    public class OrderUpdateResult
    {
        public OrderUpdateStatus Status { get; set; }
        public OrderDto? Order { get; set; }
    }
}