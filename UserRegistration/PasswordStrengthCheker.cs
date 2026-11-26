namespace UserRegistration;

public static class PasswordStrengthCheker
{
    public static int GetPasswordStrength(string? password)
    {
        if (password is null)
            return 0;
        if (password.Length == 0 || password.Any(char.IsWhiteSpace))
            return 0;

        int result = 0;
        if (password.Length >= 8 && password.Length <= 20)
            result++;
        if (password.Any(char.IsLower))
            result++;
        if (password.Any(char.IsUpper))
            result++;
        if (password.Any(char.IsDigit))
            result++;
        if (password.Any(c => "!@#$%^&*()_".Contains(c)))
            result++;

        return result;
    }
}
