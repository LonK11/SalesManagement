namespace Shared.DTOs.Products
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Amount { get; set; }
        public decimal Sum { get; set; }
        public byte[] Photo { get; set; } = Array.Empty<byte>();
        public string Description { get; set; } = string.Empty;
    }
}
