using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Validation;

namespace Shared.DTOs.Clients
{
    public class UpdateClientDto : IValidatableObject
    {
        [Required(ErrorMessage = "Фамилия обязательна.")]
        [MaxLength(50, ErrorMessage = "Фамилия не должна превышать 50 символов.")]
        public string Lastname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Имя обязательно.")]
        [MaxLength(50, ErrorMessage = "Имя не должно превышать 50 символов.")]
        public string Firstname { get; set; } = string.Empty;

        [MaxLength(50, ErrorMessage = "Отчество не должно превышать 50 символов.")]
        public string? Surname { get; set; }

        [MaxLength(100, ErrorMessage = "Email не должен превышать 100 символов.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Номер телефона обязателен.")]
        [MaxLength(20, ErrorMessage = "Номер телефона не должен превышать 20 символов.")]
        public string Phone { get; set; } = string.Empty;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            string? emailError = EmailValidator.GetEmailError(Email);

            if (emailError != null)
            {
                yield return new ValidationResult(
                    emailError,
                    new[] { nameof(Email) });
            }
        }
    }
}