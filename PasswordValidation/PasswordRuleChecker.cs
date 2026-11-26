namespace PasswordValidation;

public static class PasswordRuleChecker
{
    private const string RequiredSymbols = "*&{}|+";

    public static bool IsValid(string? password)
    {
        if (password is null || password.Length < 6 || password.Length > 18)
            return false;

        for (int i = 2; i < password.Length; i++)
        {
            if (password[i] == password[i - 1] &&
                password[i] == password[i - 2])
                return false;
        }

        bool hasDigit = password.Any(char.IsDigit);
        bool hasRequiredSymbol = password.Any(c => RequiredSymbols.Contains(c));
        return hasDigit && hasRequiredSymbol;
    }
}
