using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Orders
{
    public class UpdateOrderDto
    {
        /// <summary>
        /// Идентификатор клиента.
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Необходимо выбрать клиента.")]
        public int Id_Clients { get; set; }

        /// <summary>
        /// Идентификатор кассира.
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Необходимо выбрать кассира.")]
        public int Id_Cashier { get; set; }

        /// <summary>
        /// Идентификатор  товара.
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Необходимо выбрать товар.")]
        public int Id_Product { get; set; }

        /// <summary>
        /// Количество товара.
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "Количество товара должно быть больше нуля.")]
        public int Amount { get; set; }
    }
}