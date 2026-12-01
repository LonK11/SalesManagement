namespace WebAPI.Services
{
    public enum OrderDeleteStatus
    {
        Deleted,
        NotFound
    }

    public class OrderDeleteResult
    {
        public OrderDeleteStatus Status { get; set; }
    }
}