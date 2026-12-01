namespace Shared.DTOs.Auth
{
    public class AuthResponseDto
    {
        public int Id { get; set; }
        public string Lastname { get; set; } = string.Empty;
        public string Firstname { get; set; } = string.Empty;
        public string? Surname { get; set; }
        public string Login { get; set; } = string.Empty;
        public int IdRole { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}