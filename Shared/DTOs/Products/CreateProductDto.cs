using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Products
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "Название товара обязательно.")]
        public string Name { get; set; } = string.Empty;
        [Range(0, int.MaxValue,
            ErrorMessage = "Количество товара не может быть отрицательным.")]
        public int Amount { get; set; }
        [Range(0.0, double.MaxValue,
            ErrorMessage = "Стоимость должна быть неотрицательной.")]
        public decimal Sum { get; set; }
        public byte[] Photo { get; set; } = Array.Empty<byte>();
        [Required(ErrorMessage = "Описание товара обязательно.")]
        public string Description { get; set; } = string.Empty;
    }
}
