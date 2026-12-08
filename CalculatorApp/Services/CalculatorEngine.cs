namespace CalculatorApp.Services;

/// <summary>
/// UI-independent stateful calculator engine managing display, expression,
/// chained operations, error recovery, and calculation history.
/// </summary>
public sealed class CalculatorEngine
{
    private readonly List<string> _history = new();
    private bool _isNewEntry = true;
    private bool _hasPendingOperation;

    public double FirstNumber { get; private set; }
    public double SecondNumber { get; private set; }
    public double Result { get; private set; }
    public string Operation { get; private set; } = string.Empty;
    public string DisplayText { get; private set; } = "0";
    public string ExpressionText { get; private set; } = string.Empty;
    public bool HasError { get; private set; }
    public IReadOnlyList<string> History => _history;

    public void InputDigit(string digit)
    {
        if (string.IsNullOrEmpty(digit) || digit.Length != 1 || !char.IsAsciiDigit(digit[0]))
        {
            throw new ArgumentException($"Digit tidak valid: '{digit}'.", nameof(digit));
        }

        if (HasError)
        {
            Clear();
        }

        if (_isNewEntry)
        {
            if (!_hasPendingOperation)
            {
                ExpressionText = string.Empty;
            }

            DisplayText = digit;
            _isNewEntry = false;
            return;
        }

        if (DisplayText == "0")
        {
            DisplayText = digit;
        }
        else if (DisplayText == "-0")
        {
            DisplayText = "-" + digit;
        }
        else
        {
            DisplayText += digit;
        }
    }

    public void InputDecimal()
    {
        if (HasError)
        {
            Clear();
        }

        if (_isNewEntry)
        {
            if (!_hasPendingOperation)
            {
                ExpressionText = string.Empty;
            }

            DisplayText = "0.";
            _isNewEntry = false;
            return;
        }

        if (!DisplayText.Contains('.'))
        {
            DisplayText += ".";
        }
    }

    public void SelectOperator(string rawOperator)
    {
        if (HasError)
        {
            Clear();
        }

        string normalized = CalculatorService.NormalizeOperator(rawOperator);

        if (_hasPendingOperation && !_isNewEntry)
        {
            EvaluateInternal();
            FirstNumber = Result;
        }
        else
        {
            FirstNumber = CalculatorService.ParseNumber(DisplayText);
        }

        Operation = normalized;
        _hasPendingOperation = true;
        _isNewEntry = true;
        ExpressionText = $"{CalculatorService.FormatNumber(FirstNumber)} {Operation}";
    }

    public double Evaluate()
    {
        if (HasError)
        {
            Clear();
            return 0;
        }

        if (string.IsNullOrEmpty(Operation))
        {
            Result = CalculatorService.ParseNumber(DisplayText);
            DisplayText = CalculatorService.FormatNumber(Result);
            _isNewEntry = true;
            return Result;
        }

        return EvaluateInternal();
    }

    public void Clear()
    {
        FirstNumber = 0;
        SecondNumber = 0;
        Result = 0;
        Operation = string.Empty;
        DisplayText = "0";
        ExpressionText = string.Empty;
        HasError = false;
        _hasPendingOperation = false;
        _isNewEntry = true;
    }

    public void RecoverFromError()
    {
        Clear();
    }

    public void Backspace()
    {
        if (HasError)
        {
            Clear();
            return;
        }

        if (_isNewEntry)
        {
            return;
        }

        if (DisplayText.Length <= 1 || (DisplayText.Length == 2 && DisplayText.StartsWith('-')))
        {
            DisplayText = "0";
            _isNewEntry = true;
        }
        else
        {
            DisplayText = DisplayText[..^1];
            if (DisplayText == "-0")
            {
                DisplayText = "0";
                _isNewEntry = true;
            }
        }
    }

    public void ToggleSign()
    {
        if (HasError)
        {
            Clear();
            return;
        }

        double current = CalculatorService.ParseNumber(DisplayText);
        double toggled = CalculatorService.ToggleSign(current);
        DisplayText = CalculatorService.FormatNumber(toggled);
        if (toggled != 0)
        {
            _isNewEntry = false;
        }
    }

    public void ApplyPercent()
    {
        if (HasError)
        {
            Clear();
            return;
        }

        double current = CalculatorService.ParseNumber(DisplayText);
        double pct = CalculatorService.ToPercent(
            current,
            _hasPendingOperation ? FirstNumber : null,
            _hasPendingOperation ? Operation : null);
        DisplayText = CalculatorService.FormatNumber(pct);
        _isNewEntry = false;
    }

    public bool LoadFromHistoryEntry(string entry)
    {
        if (string.IsNullOrWhiteSpace(entry))
        {
            return false;
        }

        int eqIdx = entry.LastIndexOf(" = ", StringComparison.Ordinal);
        if (eqIdx < 0)
        {
            return false;
        }

        string rawValue = entry[(eqIdx + 3)..].Trim();
        try
        {
            double parsed = CalculatorService.ParseNumber(rawValue);
            Clear();
            DisplayText = CalculatorService.FormatNumber(parsed);
            _isNewEntry = false;
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public void ClearHistory()
    {
        _history.Clear();
    }

    private double EvaluateInternal()
    {
        SecondNumber = CalculatorService.ParseNumber(DisplayText);
        string firstStr = CalculatorService.FormatNumber(FirstNumber);
        string secondStr = CalculatorService.FormatNumber(SecondNumber);

        try
        {
            Result = CalculatorService.Calculate(FirstNumber, SecondNumber, Operation);
        }
        catch (Exception)
        {
            HasError = true;
            DisplayText = "Error";
            ExpressionText = $"{firstStr} {Operation} {secondStr} = Error";
            throw;
        }

        string resultStr = CalculatorService.FormatNumber(Result);
        string historyItem = $"{firstStr} {Operation} {secondStr} = {resultStr}";

        _history.Insert(0, historyItem);
        DisplayText = resultStr;
        ExpressionText = historyItem;
        FirstNumber = Result;
        Operation = string.Empty;
        _hasPendingOperation = false;
        _isNewEntry = true;

        return Result;
    }
}
