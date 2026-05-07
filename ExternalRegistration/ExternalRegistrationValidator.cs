using System.Text.RegularExpressions;

namespace ExternalRegistration;

public sealed record RegistrationResult(bool Success, string Message);

public static class ExternalRegistrationValidator
{
    private static readonly HashSet<string> ReservedLogins = new(StringComparer.OrdinalIgnoreCase)
    {
        "admin",
        "root",
        "user"
    };

    public static RegistrationResult Validate(string login, string password, string confirmation)
    {
        if (ReservedLogins.Contains(login))
        {
            return new RegistrationResult(false, "Логин занят.");
        }

        if (login.StartsWith("+") && !Regex.IsMatch(login, @"^\+\d-\d{3}-\d{3}-\d{4}$"))
        {
            return new RegistrationResult(false, "Телефон неверный.");
        }

        if (login.Contains("@") && !login.Contains("."))
        {
            return new RegistrationResult(false, "Email неверный.");
        }

        if (!login.StartsWith("+") && !login.Contains("@") && login.Length < 5)
        {
            return new RegistrationResult(false, "Логин короткий.");
        }

        if (password.Length < 7)
        {
            return new RegistrationResult(false, "Пароль короткий.");
        }

        if (!password.Any(char.IsUpper))
        {
            return new RegistrationResult(false, "Нет заглавной буквы.");
        }

        if (!password.Any(char.IsLower))
        {
            return new RegistrationResult(false, "Нет строчной буквы.");
        }

        if (!password.Any(char.IsDigit))
        {
            return new RegistrationResult(false, "Нет цифры.");
        }

        if (password != confirmation)
        {
            return new RegistrationResult(false, "Пароли отличаются.");
        }

        return new RegistrationResult(true, string.Empty);
    }
}
