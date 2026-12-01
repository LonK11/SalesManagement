using Shared.DTOs.Auth;

namespace DesktopApp.Models
{
    public class UserSession
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;

        public void SetUser(AuthResponseDto user)
        {
            Id = user.Id;
            Login = user.Login;
            Firstname = user.Firstname;
            Lastname = user.Lastname;
            RoleName = user.RoleName;
            Token = user.Token;
        }

        public void Clear()
        {
            Id = 0;
            Login = string.Empty;
            Firstname = string.Empty;
            Lastname = string.Empty;
            RoleName = string.Empty;
            Token = string.Empty;
        }
    }
}
