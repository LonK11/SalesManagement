namespace WebAPI.Entities
{
    public class Cashier
    {
        public int Id { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? Surname { get; set; }
        public string Login { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public int IdRole { get; set; }
        public Role Role { get; set; } = null;
    }
}

