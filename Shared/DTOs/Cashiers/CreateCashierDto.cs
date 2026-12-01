using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Cashiers
{
    public class CreateCashierDto
    {
        [Required(ErrorMessage = "Фамилия обязательна для заполнения.")]
        [StringLength(50, ErrorMessage = "Фамилия не должна превышать 50 символов.")]
        public string Lastname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Имя обязательно для заполнения.")]
        [StringLength(50, ErrorMessage = "Имя не должно превышать 50 символов.")]
        public string Firstname { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Отчество не должно превышать 50 символов.")]
        public string? Surname { get; set; }

        [Required(ErrorMessage = "Логин обязателен для заполнения.")]
        [StringLength(50, ErrorMessage = "Логин не должен превышать 50 символов.")]
        public string Login { get; set; } = string.Empty;

        [Required(ErrorMessage = "Пароль обязателен для заполнения.")]
        [MinLength(8, ErrorMessage = "Пароль должен содержать не менее 8 символов.")]
        public string Password { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Необходимо выбрать существующую роль.")]
        public int IdRole { get; set; }
    }
}