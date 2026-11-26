using Microsoft.VisualStudio.TestTools.UnitTesting;
using PasswordValidation;

namespace PasswordValidationTests;

[TestClass]
public class PasswordRuleCheckerTests
{
    [TestMethod]
    public void ValidPassword_ReturnsTrue()
    {
        Assert.IsTrue(PasswordRuleChecker.IsValid("Abc123*"));
    }

    [TestMethod]
    public void ShorterThanSixCharacters_ReturnsFalse()
    {
        Assert.IsFalse(PasswordRuleChecker.IsValid("Ab1*"));
    }

    [TestMethod]
    public void SixCharacters_ReturnsTrue()
    {
        Assert.IsTrue(PasswordRuleChecker.IsValid("A123*+"));
    }

    [TestMethod]
    public void EighteenCharacters_ReturnsTrue()
    {
        Assert.IsTrue(PasswordRuleChecker.IsValid("abcdefghijklmnop1*"));
    }

    [TestMethod]
    public void LongerThanEighteenCharacters_ReturnsFalse()
    {
        Assert.IsFalse(PasswordRuleChecker.IsValid("abcdefghijklmnopq1*"));
    }

    [TestMethod]
    public void WithoutDigit_ReturnsFalse()
    {
        Assert.IsFalse(PasswordRuleChecker.IsValid("Abcdef*"));
    }

    [TestMethod]
    public void WithoutRequiredSymbol_ReturnsFalse()
    {
        Assert.IsFalse(PasswordRuleChecker.IsValid("Abcdef1"));
    }

    [TestMethod]
    public void ThreeRepeatedCharacters_ReturnsFalse()
    {
        Assert.IsFalse(PasswordRuleChecker.IsValid("aaa12*"));
    }

    [TestMethod]
    public void TwoRepeatedCharacters_AreAllowed()
    {
        Assert.IsTrue(PasswordRuleChecker.IsValid("Aabb12*"));
    }

    [TestMethod]
    public void SymbolOutsideRequiredSet_ReturnsFalse()
    {
        Assert.IsFalse(PasswordRuleChecker.IsValid("Abc123#"));
    }
}
