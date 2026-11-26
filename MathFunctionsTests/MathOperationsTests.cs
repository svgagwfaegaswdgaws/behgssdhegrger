using Microsoft.VisualStudio.TestTools.UnitTesting;
using MathFunctions;

namespace MathFunctionsTests;

[TestClass]
public class MathOperationsTests
{
    [TestMethod]
    public void Subtract_PositiveResult()
    {
        Assert.AreEqual(7, MathOperations.Subtract(10, 3));
    }

    [TestMethod]
    public void Subtract_NegativeResult()
    {
        Assert.AreEqual(-7, MathOperations.Subtract(3, 10));
    }

    [TestMethod]
    public void Multiply_PositiveResult()
    {
        Assert.AreEqual(6, MathOperations.Multiply(2, 3));
    }

    [TestMethod]
    public void Multiply_NegativeResult()
    {
        Assert.AreEqual(-6, MathOperations.Multiply(-2, 3));
    }

    [TestMethod]
    public void Divide_PositiveResult()
    {
        Assert.AreEqual(5, MathOperations.Divide(10, 2));
    }

    [TestMethod]
    public void Divide_NegativeResult()
    {
        Assert.AreEqual(-5, MathOperations.Divide(-10, 2));
    }
}
