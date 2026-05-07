using ExternalRegistration;

namespace ExternalRegistration.Tests;

public class ExternalRegistrationValidatorTests
{
    [Theory]
    [InlineData("student_01", "Пароль1!")]
    [InlineData("+7-913-555-4433", "Тест123!")]
    [InlineData("student@example.com", "Секрет7#")]
    public void ValidData_ReturnsSuccess(string login, string password)
    {
        var result = ExternalRegistrationValidator.Validate(login, password, password);

        Assert.True(result.Success);
        Assert.Equal(string.Empty, result.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyLogin_ReturnsError(string login)
    {
        var result = ExternalRegistrationValidator.Validate(login, "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
    }

    [Fact]
    public void LoginWithSpace_ReturnsError()
    {
        var result = ExternalRegistrationValidator.Validate("user name", "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
    }

    [Theory]
    [InlineData("admin")]
    [InlineData("root")]
    [InlineData("user")]
    [InlineData("test_user")]
    [InlineData("support")]
    [InlineData("manager")]
    [InlineData("ivan_2024")]
    [InlineData("+7-999-111-2233")]
    [InlineData("demo@example.com")]
    public void ReservedLogin_ReturnsError(string login)
    {
        var result = ExternalRegistrationValidator.Validate(login, "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
    }

    [Theory]
    [InlineData("+7-913-55-4433")]
    [InlineData("+77-913-555-4433")]
    [InlineData("7-913-555-4433")]
    public void InvalidPhone_ReturnsError(string login)
    {
        var result = ExternalRegistrationValidator.Validate(login, "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
    }

    [Theory]
    [InlineData("student@example")]
    [InlineData("student@")]
    [InlineData("@example.com")]
    [InlineData("student@example.")]
    public void InvalidEmail_ReturnsError(string login)
    {
        var result = ExternalRegistrationValidator.Validate(login, "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
    }

    [Theory]
    [InlineData("usr")]
    [InlineData("ab12")]
    public void ShortPlainLogin_ReturnsError(string login)
    {
        var result = ExternalRegistrationValidator.Validate(login, "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
    }

    [Theory]
    [InlineData("user-name")]
    [InlineData("юзер123")]
    [InlineData("name!")]
    public void PlainLoginWithForbiddenCharacters_ReturnsError(string login)
    {
        var result = ExternalRegistrationValidator.Validate(login, "Пароль1!", "Пароль1!");

        Assert.False(result.Success);
    }

    [Fact]
    public void EmptyPassword_ReturnsError()
    {
        var result = ExternalRegistrationValidator.Validate("student_01", "", "");

        Assert.False(result.Success);
    }

    [Fact]
    public void ShortPassword_ReturnsError()
    {
        var result = ExternalRegistrationValidator.Validate("student_01", "Па1!", "Па1!");

        Assert.False(result.Success);
    }

    [Fact]
    public void PasswordWithSpace_ReturnsError()
    {
        var result = ExternalRegistrationValidator.Validate("student_01", "Пароль 1!", "Пароль 1!");

        Assert.False(result.Success);
    }

    [Theory]
    [InlineData("Password1!")]
    [InlineData("ПарольA1!")]
    public void PasswordWithForbiddenCharacters_ReturnsError(string password)
    {
        var result = ExternalRegistrationValidator.Validate("student_01", password, password);

        Assert.False(result.Success);
    }

    [Fact]
    public void PasswordWithoutUppercase_ReturnsError()
    {
        var result = ExternalRegistrationValidator.Validate("student_01", "пароль1!", "пароль1!");

        Assert.False(result.Success);
    }

    [Fact]
    public void PasswordWithoutLowercase_ReturnsError()
    {
        var result = ExternalRegistrationValidator.Validate("student_01", "ПАРОЛЬ1!", "ПАРОЛЬ1!");

        Assert.False(result.Success);
    }

    [Fact]
    public void PasswordWithoutDigit_ReturnsError()
    {
        var result = ExternalRegistrationValidator.Validate("student_01", "Пароль!!", "Пароль!!");

        Assert.False(result.Success);
    }

    [Fact]
    public void PasswordWithoutSpecialCharacter_ReturnsError()
    {
        var result = ExternalRegistrationValidator.Validate("student_01", "Пароль1", "Пароль1");

        Assert.False(result.Success);
    }

    [Fact]
    public void EmptyConfirmation_ReturnsError()
    {
        var result = ExternalRegistrationValidator.Validate("student_01", "Пароль1!", "");

        Assert.False(result.Success);
    }

    [Fact]
    public void PasswordMismatch_ReturnsError()
    {
        var result = ExternalRegistrationValidator.Validate("student_01", "Пароль1!", "Пароль2!");

        Assert.False(result.Success);
    }
}
