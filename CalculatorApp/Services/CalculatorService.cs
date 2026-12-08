using System.Globalization;

namespace CalculatorApp.Services;

/// <summary>
/// Pure arithmetic and number-formatting service for CalculatorApp.
/// </summary>
public static class CalculatorService
{
    public static string NormalizeOperator(string operation)
    {
        return operation.Trim() switch
        {
            "+" => "+",
            "−" or "-" => "−",
            "×" or "*" or "x" or "X" => "×",
            "÷" or "/" => "÷",
            _ => throw new InvalidOperationException($"Operator tidak dikenal: '{operation}'.")
        };
    }

    public static double Calculate(double firstNumber, double secondNumber, string operation)
    {
        string op = NormalizeOperator(operation);

        double result = op switch
        {
            "+" => firstNumber + secondNumber,
            "−" => firstNumber - secondNumber,
            "×" => firstNumber * secondNumber,
            "÷" => secondNumber == 0
                ? throw new DivideByZeroException("Tidak dapat membagi dengan nol.")
                : firstNumber / secondNumber,
            _ => throw new InvalidOperationException($"Operator tidak dikenal: '{operation}'.")
        };

        if (double.IsNaN(result) || double.IsInfinity(result))
        {
            throw new OverflowException("Hasil perhitungan melebihi batas numerik.");
        }

        return result == 0 ? 0 : result;
    }

    public static double ToggleSign(double value)
    {
        return value == 0 ? 0 : -value;
    }

    public static double ToPercent(double value, double? baseNumber = null, string? operation = null)
    {
        if (baseNumber.HasValue && !string.IsNullOrWhiteSpace(operation))
        {
            string op = NormalizeOperator(operation);
            if (op is "+" or "−")
            {
                return baseNumber.Value * (value / 100.0);
            }
        }

        return value / 100.0;
    }

    public static double ParseNumber(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new FormatException("Input angka tidak boleh kosong.");
        }

        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
        {
            throw new FormatException($"Format angka tidak valid: '{text}'.");
        }

        return value;
    }

    public static string FormatNumber(double value)
    {
        double normalized = value == 0 ? 0 : value;
        return normalized.ToString("G15", CultureInfo.InvariantCulture);
    }
}
