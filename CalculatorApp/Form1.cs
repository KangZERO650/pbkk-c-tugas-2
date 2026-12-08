using CalculatorApp.Services;

namespace CalculatorApp;

public partial class Form1 : Form
{
    private readonly CalculatorEngine _engine = new();

    public Form1()
    {
        InitializeComponent();
        SyncUi();
    }

    private void NumberButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }

        _engine.InputDigit(button.Text);
        SyncUi();
    }

    private void OperatorButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }

        try
        {
            _engine.SelectOperator(button.Text);
            SyncUi();
        }
        catch (Exception ex)
        {
            ShowErrorAndRecover(ex);
        }
    }

    private void btnEquals_Click(object? sender, EventArgs e)
    {
        try
        {
            _engine.Evaluate();
            SyncUi();
        }
        catch (Exception ex)
        {
            ShowErrorAndRecover(ex);
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        _engine.Clear();
        SyncUi();
    }

    private void btnDecimal_Click(object? sender, EventArgs e)
    {
        _engine.InputDecimal();
        SyncUi();
    }

    private void btnBackspace_Click(object? sender, EventArgs e)
    {
        _engine.Backspace();
        SyncUi();
    }

    private void btnSign_Click(object? sender, EventArgs e)
    {
        try
        {
            _engine.ToggleSign();
            SyncUi();
        }
        catch (Exception ex)
        {
            ShowErrorAndRecover(ex);
        }
    }

    private void btnPercent_Click(object? sender, EventArgs e)
    {
        try
        {
            _engine.ApplyPercent();
            SyncUi();
        }
        catch (Exception ex)
        {
            ShowErrorAndRecover(ex);
        }
    }

    private void btnClearHistory_Click(object? sender, EventArgs e)
    {
        _engine.ClearHistory();
        SyncUi();
    }

    private void lstHistory_DoubleClick(object? sender, EventArgs e)
    {
        if (lstHistory.SelectedItem is string entry && _engine.LoadFromHistoryEntry(entry))
        {
            SyncUi();
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.D0 or Keys.NumPad0:
                btn0.PerformClick();
                return true;
            case Keys.D1 or Keys.NumPad1:
                btn1.PerformClick();
                return true;
            case Keys.D2 or Keys.NumPad2:
                btn2.PerformClick();
                return true;
            case Keys.D3 or Keys.NumPad3:
                btn3.PerformClick();
                return true;
            case Keys.D4 or Keys.NumPad4:
                btn4.PerformClick();
                return true;
            case Keys.D5 or Keys.NumPad5:
                btn5.PerformClick();
                return true;
            case Keys.D6 or Keys.NumPad6:
                btn6.PerformClick();
                return true;
            case Keys.D7 or Keys.NumPad7:
                btn7.PerformClick();
                return true;
            case Keys.D8 or Keys.NumPad8:
                btn8.PerformClick();
                return true;
            case Keys.D9 or Keys.NumPad9:
                btn9.PerformClick();
                return true;
            case Keys.OemPeriod or Keys.Decimal:
                btnDecimal.PerformClick();
                return true;
            case Keys.Add or (Keys.Shift | Keys.Oemplus):
                btnPlus.PerformClick();
                return true;
            case Keys.Subtract or Keys.OemMinus:
                btnMinus.PerformClick();
                return true;
            case Keys.Multiply or (Keys.Shift | Keys.D8):
                btnMultiply.PerformClick();
                return true;
            case Keys.Divide or Keys.OemQuestion:
                btnDivide.PerformClick();
                return true;
            case Keys.Shift | Keys.D5:
                btnPercent.PerformClick();
                return true;
            case Keys.Enter or Keys.Oemplus:
                btnEquals.PerformClick();
                return true;
            case Keys.Escape:
                btnClear.PerformClick();
                return true;
            case Keys.Back:
                btnBackspace.PerformClick();
                return true;
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    private void ShowErrorAndRecover(Exception ex)
    {
        SyncUi();
        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        _engine.RecoverFromError();
        SyncUi();
    }

    private void SyncUi()
    {
        txtDisplay.Text = _engine.DisplayText;
        lblExpression.Text = _engine.ExpressionText;

        lstHistory.BeginUpdate();
        lstHistory.Items.Clear();
        foreach (string item in _engine.History)
        {
            lstHistory.Items.Add(item);
        }
        lstHistory.EndUpdate();
    }
}
