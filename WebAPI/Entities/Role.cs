namespace WebAPI.Entities
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Cashier> Cashiers { get; set; }
            = new List<Cashier>();
    }
}
