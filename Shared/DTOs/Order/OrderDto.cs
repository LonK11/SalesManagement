namespace Shared.DTOs.Orders
{
    public class OrderDto
    {
        /// <summary>
        /// Идентификатор заказа.
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Идентификатор клиента.
        /// </summary>
        public int Id_Clients { get; set; }
        /// <summary>
        /// Имя клиента.
        /// </summary>
        public string ClientName { get; set; } = string.Empty;
        /// <summary>
        /// Идентификатор кассира.
        /// </summary>
        public int Id_Cashier { get; set; }
        /// <summary>
        /// Имя кассира.
        /// </summary>
        public string CashierName { get; set; } = string.Empty;
        /// <summary>
        /// Дата заказа.
        /// </summary>
        public DateTime Date_Order { get; set; }
        /// <summary>
        /// Идентификатор товара.
        /// </summary>  
        public int Id_Product { get; set; }
        /// <summary>
        /// Название товара.
        /// </summary>
        public string ProductName { get; set; } = string.Empty;
        /// <summary>
        /// Количество товара.
        /// </summary>
        public int Amount { get; set; }
        /// <summary>
        /// Сумма заказа.
        /// </summary>
        public decimal Sum { get; set; }
    }
}