using CalculatorApp.Services;

namespace CalculatorApp.Tests;

[TestClass]
public class CalculatorEngineTests
{
    private static void TypeNumber(CalculatorEngine engine, string text)
    {
        foreach (char c in text)
        {
            if (c == '.')
            {
                engine.InputDecimal();
            }
            else
            {
                engine.InputDigit(c.ToString());
            }
        }
    }

    [TestMethod]
    public void Langkah8_Scenario1_Addition_10Plus20_Equals30()
    {
        var engine = new CalculatorEngine();
        TypeNumber(engine, "10");
        engine.SelectOperator("+");
        TypeNumber(engine, "20");

        double result = engine.Evaluate();

        Assert.AreEqual(30, result, 1e-9);
        Assert.AreEqual("30", engine.DisplayText);
        Assert.AreEqual(1, engine.History.Count);
        Assert.AreEqual("10 + 20 = 30", engine.History[0]);
    }

    [TestMethod]
    public void Langkah8_Scenario2_Subtraction_30Minus12_Equals18()
    {
        var engine = new CalculatorEngine();
        TypeNumber(engine, "30");
        engine.SelectOperator("−");
        TypeNumber(engine, "12");

        Assert.AreEqual(18, engine.Evaluate(), 1e-9);
        Assert.AreEqual("18", engine.DisplayText);
    }

    [TestMethod]
    public void Langkah8_Scenario3_Multiplication_6Times7_Equals42()
    {
        var engine = new CalculatorEngine();
        TypeNumber(engine, "6");
        engine.SelectOperator("×");
        TypeNumber(engine, "7");

        Assert.AreEqual(42, engine.Evaluate(), 1e-9);
        Assert.AreEqual("42", engine.DisplayText);
    }

    [TestMethod]
    public void Langkah8_Scenario4_Division_100Div4_Equals25()
    {
        var engine = new CalculatorEngine();
        TypeNumber(engine, "100");
        engine.SelectOperator("÷");
        TypeNumber(engine, "4");

        Assert.AreEqual(25, engine.Evaluate(), 1e-9);
        Assert.AreEqual("25", engine.DisplayText);
    }

    [TestMethod]
    public void Langkah8_Scenario5_DecimalGuard_2Point5Times4_Equals10()
    {
        var engine = new CalculatorEngine();
        engine.InputDigit("2");
        engine.InputDecimal();
        engine.InputDecimal(); // Duplicate decimal must be ignored
        engine.InputDigit("5");
        Assert.AreEqual("2.5", engine.DisplayText);

        engine.SelectOperator("×");
        engine.InputDigit("4");

        Assert.AreEqual(10, engine.Evaluate(), 1e-9);
        Assert.AreEqual("10", engine.DisplayText);
    }

    [TestMethod]
    public void Langkah8_Scenario6_DivideByZero_SetsErrorAndRecoversCleanly()
    {
        var engine = new CalculatorEngine();
        TypeNumber(engine, "10");
        engine.SelectOperator("÷");
        engine.InputDigit("0");

        Assert.ThrowsException<DivideByZeroException>(() => engine.Evaluate());
        Assert.IsTrue(engine.HasError);
        Assert.AreEqual("Error", engine.DisplayText);

        engine.RecoverFromError();
        Assert.IsFalse(engine.HasError);
        Assert.AreEqual("0", engine.DisplayText);

        // Calculator must immediately work again after error recovery
        engine.InputDigit("5");
        engine.SelectOperator("+");
        engine.InputDigit("3");
        Assert.AreEqual(8, engine.Evaluate(), 1e-9);
    }

    [TestMethod]
    public void Langkah8_Scenario7_Clear_ResetsStateToZero()
    {
        var engine = new CalculatorEngine();
        TypeNumber(engine, "99");
        engine.SelectOperator("+");
        TypeNumber(engine, "1");
        engine.Clear();

        Assert.AreEqual("0", engine.DisplayText);
        Assert.AreEqual(string.Empty, engine.ExpressionText);
        Assert.AreEqual(string.Empty, engine.Operation);
        Assert.AreEqual(0, engine.FirstNumber);
        Assert.AreEqual(0, engine.SecondNumber);
        Assert.AreEqual(0, engine.Result);
    }

    [TestMethod]
    public void ChainedOperations_AndOperatorSwitch_WorkAsExpected()
    {
        var engine = new CalculatorEngine();
        TypeNumber(engine, "10");
        engine.SelectOperator("+");
        engine.SelectOperator("−"); // Switch operator before entering second number
        TypeNumber(engine, "4");
        engine.SelectOperator("×"); // Evaluates 10 - 4 = 6, then chains ×
        Assert.AreEqual("6", engine.DisplayText);

        TypeNumber(engine, "5");
        Assert.AreEqual(30, engine.Evaluate(), 1e-9);
        Assert.AreEqual(2, engine.History.Count);
        Assert.AreEqual("6 × 5 = 30", engine.History[0]);
        Assert.AreEqual("10 − 4 = 6", engine.History[1]);
    }

    [TestMethod]
    public void Backspace_SignToggle_Percent_AndHistoryLoad_WorkCorrectly()
    {
        var engine = new CalculatorEngine();
        TypeNumber(engine, "125");
        engine.Backspace();
        Assert.AreEqual("12", engine.DisplayText);

        engine.ToggleSign();
        Assert.AreEqual("-12", engine.DisplayText);

        engine.Clear();
        TypeNumber(engine, "200");
        engine.SelectOperator("+");
        TypeNumber(engine, "10");
        engine.ApplyPercent(); // 10% of 200 = 20
        Assert.AreEqual("20", engine.DisplayText);
        Assert.AreEqual(220, engine.Evaluate(), 1e-9);

        Assert.IsTrue(engine.LoadFromHistoryEntry("200 + 20 = 220"));
        Assert.AreEqual("220", engine.DisplayText);

        engine.ClearHistory();
        Assert.AreEqual(0, engine.History.Count);
    }
}
