namespace Shared.DTOs.Clients
{
    public class ClientDto
    {
        public int Id { get; set; }
        public string Lastname { get; set; } = string.Empty;
        public string Firstname { get; set; } = string.Empty;
        public string? Surname { get; set; }
        public string? Email { get; set; }
        public string Phone { get; set; } = string.Empty;
    }
}