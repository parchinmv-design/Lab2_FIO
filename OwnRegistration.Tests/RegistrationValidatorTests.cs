using OwnRegistration;

namespace OwnRegistration.Tests;

public class RegistrationValidatorTests
{
    public static IEnumerable<object[]> ValidRegistrations =>
    [
        ["student_01", "Пароль1!"],
        ["+7-913-555-4433", "Тест123!"],
        ["student@example.com", "Секрет7#"],
        ["User_999", "Якорь77!"]
    ];

    [Theory]
    [MemberData(nameof(ValidRegistrations))]
    public void ValidData_ReturnsSuccess(string login, string password)
    {
        var result = RegistrationValidator.Validate(login, password, password);

        Assert.True(result.Success);
        Assert.Equal(string.Empty, result.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyLogin_ReturnsError(string login)
    {
        var result = RegistrationValidator.Validate(login, "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
        Assert.Contains("пустым", result.Message);
    }

    [Fact]
    public void LoginWithSpace_ReturnsError()
    {
        var result = RegistrationValidator.Validate("user name", "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
        Assert.Contains("пробельные", result.Message);
    }

    [Theory]
    [InlineData("admin")]
    [InlineData("ADMIN")]
    [InlineData("demo@example.com")]
    [InlineData("+7-999-111-2233")]
    public void ReservedLogin_ReturnsError(string login)
    {
        var result = RegistrationValidator.Validate(login, "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
        Assert.Contains("занят", result.Message);
    }

    [Theory]
    [InlineData("+7-913-55-4433")]
    [InlineData("+77-913-555-4433")]
    public void InvalidPhone_ReturnsError(string login)
    {
        var result = RegistrationValidator.Validate(login, "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
        Assert.Contains("Телефон", result.Message);
    }

    [Fact]
    public void PhoneWithoutPlus_IsRejectedAsInvalidPlainLogin()
    {
        var result = RegistrationValidator.Validate("7-913-555-4433", "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
        Assert.Contains("латиницу", result.Message);
    }

    [Theory]
    [InlineData("student@example")]
    [InlineData("student@")]
    [InlineData("@example.com")]
    public void InvalidEmail_ReturnsError(string login)
    {
        var result = RegistrationValidator.Validate(login, "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
        Assert.Contains("почта", result.Message);
    }

    [Theory]
    [InlineData("usr")]
    [InlineData("ab12")]
    public void ShortPlainLogin_ReturnsError(string login)
    {
        var result = RegistrationValidator.Validate(login, "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
        Assert.Contains("минимум 5", result.Message);
    }

    [Theory]
    [InlineData("user-name")]
    [InlineData("юзер123")]
    [InlineData("name!")]
    public void PlainLoginWithForbiddenCharacters_ReturnsError(string login)
    {
        var result = RegistrationValidator.Validate(login, "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
        Assert.Contains("латиницу", result.Message);
    }

    [Fact]
    public void EmptyPassword_ReturnsError()
    {
        var result = RegistrationValidator.Validate("student_01", "", "");

        Assert.False(result.Success);
        Assert.Contains("Пароль", result.Message);
    }

    [Fact]
    public void ShortPassword_ReturnsError()
    {
        var result = RegistrationValidator.Validate("student_01", "Па1!", "Па1!");

        Assert.False(result.Success);
        Assert.Contains("минимум 7", result.Message);
    }

    [Fact]
    public void PasswordWithSpace_ReturnsError()
    {
        var result = RegistrationValidator.Validate("student_01", "Пароль 1!", "Пароль 1!");

        Assert.False(result.Success);
        Assert.Contains("пробельные", result.Message);
    }

    [Theory]
    [InlineData("Password1!")]
    [InlineData("ПарольA1!")]
    public void PasswordWithForbiddenCharacters_ReturnsError(string password)
    {
        var result = RegistrationValidator.Validate("student_01", password, password);

        Assert.False(result.Success);
        Assert.Contains("кириллицу", result.Message);
    }

    [Fact]
    public void PasswordWithoutUppercase_ReturnsError()
    {
        var result = RegistrationValidator.Validate("student_01", "пароль1!", "пароль1!");

        Assert.False(result.Success);
        Assert.Contains("заглавную", result.Message);
    }

    [Fact]
    public void PasswordWithoutLowercase_ReturnsError()
    {
        var result = RegistrationValidator.Validate("student_01", "ПАРОЛЬ1!", "ПАРОЛЬ1!");

        Assert.False(result.Success);
        Assert.Contains("строчную", result.Message);
    }

    [Fact]
    public void PasswordWithoutDigit_ReturnsError()
    {
        var result = RegistrationValidator.Validate("student_01", "Пароль!!", "Пароль!!");

        Assert.False(result.Success);
        Assert.Contains("цифру", result.Message);
    }

    [Fact]
    public void PasswordWithoutSpecialCharacter_ReturnsError()
    {
        var result = RegistrationValidator.Validate("student_01", "Пароль1", "Пароль1");

        Assert.False(result.Success);
        Assert.Contains("спецсимвол", result.Message);
    }

    [Fact]
    public void EmptyConfirmation_ReturnsError()
    {
        var result = RegistrationValidator.Validate("student_01", "Пароль1!", "");

        Assert.False(result.Success);
        Assert.Contains("Подтверждение", result.Message);
    }

    [Fact]
    public void PasswordMismatch_ReturnsError()
    {
        var result = RegistrationValidator.Validate("student_01", "Пароль1!", "Пароль2!");

        Assert.False(result.Success);
        Assert.Contains("совпадать", result.Message);
    }

    [Fact]
    public void EqualPasswords_HaveEqualMasks()
    {
        Assert.Equal(RegistrationValidator.Mask("Пароль1!"), RegistrationValidator.Mask("Пароль1!"));
    }

    [Fact]
    public void DifferentPasswords_HaveDifferentMasks()
    {
        Assert.NotEqual(RegistrationValidator.Mask("Пароль1!"), RegistrationValidator.Mask("Пароль2!"));
    }
}
