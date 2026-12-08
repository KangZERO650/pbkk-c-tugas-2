using CalculatorApp.Services;

namespace CalculatorApp.Tests;

[TestClass]
public class CalculatorServiceTests
{
    [DataTestMethod]
    [DataRow(10, 20, "+", 30)]
    [DataRow(30, 12, "−", 18)]
    [DataRow(30, 12, "-", 18)]
    [DataRow(6, 7, "×", 42)]
    [DataRow(6, 7, "*", 42)]
    [DataRow(100, 4, "÷", 25)]
    [DataRow(100, 4, "/", 25)]
    [DataRow(2.5, 4, "×", 10)]
    public void Calculate_ValidOperations_ReturnsExpectedResult(
        double first, double second, string op, double expected)
    {
        double actual = CalculatorService.Calculate(first, second, op);
        Assert.AreEqual(expected, actual, 1e-9);
    }

    [TestMethod]
    public void Calculate_DivideByZero_ThrowsDivideByZeroException()
    {
        var ex = Assert.ThrowsException<DivideByZeroException>(
            () => CalculatorService.Calculate(10, 0, "÷"));

        StringAssert.Contains(ex.Message, "nol");
    }

    [TestMethod]
    public void Calculate_UnknownOperator_ThrowsInvalidOperationException()
    {
        Assert.ThrowsException<InvalidOperationException>(
            () => CalculatorService.Calculate(5, 2, "^"));
    }

    [TestMethod]
    public void ToggleSign_NormalizesZeroAndNegatesNonZero()
    {
        Assert.AreEqual(-42, CalculatorService.ToggleSign(42));
        Assert.AreEqual(42, CalculatorService.ToggleSign(-42));
        Assert.AreEqual(0, CalculatorService.ToggleSign(0));
        Assert.AreEqual("0", CalculatorService.FormatNumber(CalculatorService.ToggleSign(0)));
    }

    [TestMethod]
    public void ToPercent_StandaloneAndAdditiveBehavior()
    {
        Assert.AreEqual(0.5, CalculatorService.ToPercent(50), 1e-9);
        Assert.AreEqual(20, CalculatorService.ToPercent(10, 200, "+"), 1e-9);
        Assert.AreEqual(0.1, CalculatorService.ToPercent(10, 200, "×"), 1e-9);
    }

    [TestMethod]
    public void ParseNumber_UsesInvariantCultureDecimalPoint()
    {
        Assert.AreEqual(2.5, CalculatorService.ParseNumber("2.5"), 1e-9);
        Assert.ThrowsException<FormatException>(() => CalculatorService.ParseNumber(""));
        Assert.ThrowsException<FormatException>(() => CalculatorService.ParseNumber("abc"));
    }
}
