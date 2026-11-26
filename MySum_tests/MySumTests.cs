using Microsoft.VisualStudio.TestTools.UnitTesting;
using MySum;

namespace MySum_tests;

[TestClass]
public class MySumTests
{
    [TestMethod]
    public void Sum_10and20_30result()
    {
        // Arrange
        int x = 10;
        int y = 20;
        int expected = 30;

        // Act
        int actual = new MySum_frm().Sum_two(x, y);

        // Assert
        Assert.AreEqual(expected, actual, $"Сумма {x} и {y} должна быть 30.");
    }
}
