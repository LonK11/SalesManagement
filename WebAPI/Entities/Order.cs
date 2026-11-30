namespace WebAPI.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int Id_Clients { get; set; }
        public int Id_Cashier { get; set; }
        public DateTime Date_Order {  get; set; }
        public int Id_Product { get; set; }
        public int Amount { get; set; }
        public Client Client { get; set; } = null;
        public Cashier Cashier { get; set; } = null;
        public Product Product { get; set; } = null;

    }
}
