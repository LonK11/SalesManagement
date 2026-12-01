using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Введите логин.")]
        public string Login { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите пароль.")]
        public string Password { get; set; } = string.Empty;
    }
}