namespace WebAPI.Services
{
    public enum OrderCreateStatus
    {
        Created,
        ClientNotFound,
        CashierNotFound,
        ProductNotFound,
        InsufficientStock
    }

    public class OrderCreateResult
    {
        public OrderCreateStatus Status { get; set; }
        public Shared.DTOs.Orders.OrderDto? Order { get; set; }
    }
}