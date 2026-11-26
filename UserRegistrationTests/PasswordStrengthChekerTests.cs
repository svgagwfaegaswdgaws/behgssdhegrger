using Microsoft.VisualStudio.TestTools.UnitTesting;
using UserRegistration;

namespace UserRegistrationTests;

[TestClass]
public class PasswordStrengthChekerTests
{
    [TestMethod]
    public void AllRules_ReturnsFivePoints()
    {
        Assert.AreEqual(5, PasswordStrengthCheker.GetPasswordStrength("FFdd35!@"));
    }

    [TestMethod]
    public void WithoutSpecialCharacter_ReturnsFourPoints()
    {
        Assert.AreEqual(4, PasswordStrengthCheker.GetPasswordStrength("FFdd35aa"));
    }
}
