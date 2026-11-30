namespace WebAPI.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Amount { get; set; }
        public decimal Sum { get; set; }
        public Byte[] Photo { get; set; }  = Array.Empty<Byte>();
        public string Description { get; set; } = string.Empty;

        public ICollection<Order> Orders { get; set; }
            = new List<Order>();
    }
}
