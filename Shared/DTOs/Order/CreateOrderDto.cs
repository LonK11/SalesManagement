using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Orders
{
    public class CreateOrderDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Необходимо выбрать клиента.")]
        public int Id_Clients { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Необходимо выбрать кассира.")]
        public int Id_Cashier { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Необходимо выбрать товар.")]
        public int Id_Product { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Количество товара должно быть больше нуля.")]
        public int Amount { get; set; }
    }
}