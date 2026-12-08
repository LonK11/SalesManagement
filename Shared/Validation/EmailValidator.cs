
using System.Linq;
using System.Text.RegularExpressions;

namespace Shared.Validation
{
    public static class EmailValidator
    {
        public static string? GetEmailError(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            email = email.Trim();

            if (email.Count(c => c == '@') != 1)
                return "Email должен содержать ровно один символ @.";

            string[] parts = email.Split('@');

            string local = parts[0];
            string domain = parts[1];

            if (string.IsNullOrWhiteSpace(local))
                return "Укажите имя почтового ящика перед символом @.";

            if (!Regex.IsMatch(local, @"^[a-zA-Z0-9._%+-]+$") ||
                local.StartsWith('.') ||
                local.EndsWith('.') ||
                local.Contains(".."))
            {
                return "До символа @ используйте латинские буквы, цифры и допустимые символы . _ % + -.";
            }

            if (string.IsNullOrWhiteSpace(domain))
                return "Укажите домен после символа @.";

            if (!domain.Contains('.'))
                return "После @ укажите домен с окончанием, например .ru или .com.";

            if (!Regex.IsMatch(domain, @"^[a-zA-Z0-9.-]+$"))
                return "Домен содержит недопустимые символы. Используйте латинские буквы, цифры и дефис.";

            string[] domainParts = domain.Split('.');

            if (domainParts.Any(part =>
                string.IsNullOrWhiteSpace(part) ||
                part.StartsWith('-') ||
                part.EndsWith('-')))
            {
                return "Проверьте части домена: они не должны быть пустыми или начинаться и заканчиваться дефисом.";
            }

            string extension = domainParts[^1];

            if (extension.Length < 2 ||
                !Regex.IsMatch(extension, @"^[a-zA-Z]+$"))
            {
                return "Окончание домена должно содержать минимум две латинские буквы.";
            }

            return null;
        }
    }
}
