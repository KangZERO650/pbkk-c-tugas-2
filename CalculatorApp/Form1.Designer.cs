#nullable enable

namespace CalculatorApp;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    // 19 Wajib HOL Controls (exact naming from Hand_on_Lab_Kalkulator_CSharp_WinForms 1.pdf)
    private Label lblTitle = null!;
    private TextBox txtDisplay = null!;
    private Button btn0 = null!;
    private Button btn1 = null!;
    private Button btn2 = null!;
    private Button btn3 = null!;
    private Button btn4 = null!;
    private Button btn5 = null!;
    private Button btn6 = null!;
    private Button btn7 = null!;
    private Button btn8 = null!;
    private Button btn9 = null!;
    private Button btnPlus = null!;
    private Button btnMinus = null!;
    private Button btnMultiply = null!;
    private Button btnDivide = null!;
    private Button btnDecimal = null!;
    private Button btnClear = null!;
    private Button btnEquals = null!;

    // Enrichment Controls (Section 5 PDF: ±, %, Backspace, Expression indicator, History Panel)
    private Label lblExpression = null!;
    private Panel pnlDisplay = null!;
    private Button btnSign = null!;
    private Button btnPercent = null!;
    private Button btnBackspace = null!;
    private Panel pnlHistory = null!;
    private Label lblHistoryTitle = null!;
    private ListBox lstHistory = null!;
    private Button btnClearHistory = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        // Palette — Modern Dark-Slate Theme
        Color bgForm = Color.FromArgb(18, 22, 31);
        Color bgDisplay = Color.FromArgb(26, 32, 44);
        Color bgHistory = Color.FromArgb(22, 27, 38);
        Color bgDigit = Color.FromArgb(38, 48, 66);
        Color bgDigitHover = Color.FromArgb(51, 65, 85);
        Color bgUtility = Color.FromArgb(55, 65, 81);
        Color bgUtilityHover = Color.FromArgb(75, 85, 99);
        Color bgClear = Color.FromArgb(153, 27, 27);
        Color bgClearHover = Color.FromArgb(185, 28, 28);
        Color bgOperator = Color.FromArgb(29, 78, 216);
        Color bgOperatorHover = Color.FromArgb(37, 99, 235);
        Color bgEquals = Color.FromArgb(5, 150, 105);
        Color bgEqualsHover = Color.FromArgb(16, 185, 129);
        Color fgPrimary = Color.FromArgb(248, 250, 252);
        Color fgMuted = Color.FromArgb(148, 163, 184);

        SuspendLayout();

        // Title Label
        lblTitle = new Label
        {
            Name = "lblTitle",
            Text = "Calculator",
            Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
            ForeColor = fgPrimary,
            AutoSize = true,
            Location = new Point(20, 16)
        };

        // Display Panel
        pnlDisplay = new Panel
        {
            Name = "pnlDisplay",
            BackColor = bgDisplay,
            Location = new Point(20, 52),
            Size = new Size(340, 96),
            Padding = new Padding(12, 8, 12, 8)
        };

        lblExpression = new Label
        {
            Name = "lblExpression",
            Text = string.Empty,
            Font = new Font("Consolas", 10.5F, FontStyle.Regular),
            ForeColor = fgMuted,
            TextAlign = ContentAlignment.MiddleRight,
            Location = new Point(10, 8),
            Size = new Size(320, 24)
        };

        txtDisplay = new TextBox
        {
            Name = "txtDisplay",
            Text = "0",
            ReadOnly = true,
            TabStop = false,
            BorderStyle = BorderStyle.None,
            BackColor = bgDisplay,
            ForeColor = fgPrimary,
            Font = new Font("Consolas", 26F, FontStyle.Bold),
            TextAlign = HorizontalAlignment.Right,
            Location = new Point(10, 38),
            Size = new Size(320, 48)
        };

        pnlDisplay.Controls.Add(lblExpression);
        pnlDisplay.Controls.Add(txtDisplay);

        // Keypad Grid: 4 cols x 5 rows (button 79x60, gap 8px)
        const int startX = 20;
        const int startY = 162;
        const int btnW = 79;
        const int btnH = 60;
        const int gap = 8;

        Button MakeButton(string name, string text, int row, int col, Color back, Color hover, float fontSize = 15F)
        {
            var btn = new Button
            {
                Name = name,
                Text = text,
                Location = new Point(startX + col * (btnW + gap), startY + row * (btnH + gap)),
                Size = new Size(btnW, btnH),
                FlatStyle = FlatStyle.Flat,
                BackColor = back,
                ForeColor = fgPrimary,
                Font = new Font("Segoe UI Semibold", fontSize, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = hover;
            btn.FlatAppearance.MouseDownBackColor = hover;
            return btn;
        }

        // Row 0: C, ⌫, %, ÷
        btnClear = MakeButton("btnClear", "C", 0, 0, bgClear, bgClearHover);
        btnBackspace = MakeButton("btnBackspace", "⌫", 0, 1, bgUtility, bgUtilityHover);
        btnPercent = MakeButton("btnPercent", "%", 0, 2, bgUtility, bgUtilityHover);
        btnDivide = MakeButton("btnDivide", "÷", 0, 3, bgOperator, bgOperatorHover, 17F);

        // Row 1: 7, 8, 9, ×
        btn7 = MakeButton("btn7", "7", 1, 0, bgDigit, bgDigitHover);
        btn8 = MakeButton("btn8", "8", 1, 1, bgDigit, bgDigitHover);
        btn9 = MakeButton("btn9", "9", 1, 2, bgDigit, bgDigitHover);
        btnMultiply = MakeButton("btnMultiply", "×", 1, 3, bgOperator, bgOperatorHover, 17F);

        // Row 2: 4, 5, 6, −
        btn4 = MakeButton("btn4", "4", 2, 0, bgDigit, bgDigitHover);
        btn5 = MakeButton("btn5", "5", 2, 1, bgDigit, bgDigitHover);
        btn6 = MakeButton("btn6", "6", 2, 2, bgDigit, bgDigitHover);
        btnMinus = MakeButton("btnMinus", "−", 2, 3, bgOperator, bgOperatorHover, 17F);

        // Row 3: 1, 2, 3, +
        btn1 = MakeButton("btn1", "1", 3, 0, bgDigit, bgDigitHover);
        btn2 = MakeButton("btn2", "2", 3, 1, bgDigit, bgDigitHover);
        btn3 = MakeButton("btn3", "3", 3, 2, bgDigit, bgDigitHover);
        btnPlus = MakeButton("btnPlus", "+", 3, 3, bgOperator, bgOperatorHover, 17F);

        // Row 4: ±, 0, ., =
        btnSign = MakeButton("btnSign", "±", 4, 0, bgUtility, bgUtilityHover);
        btn0 = MakeButton("btn0", "0", 4, 1, bgDigit, bgDigitHover);
        btnDecimal = MakeButton("btnDecimal", ".", 4, 2, bgDigit, bgDigitHover, 18F);
        btnEquals = MakeButton("btnEquals", "=", 4, 3, bgEquals, bgEqualsHover, 18F);

        // Wire Shared & Dedicated Event Handlers
        foreach (Button digitBtn in new[] { btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 })
        {
            digitBtn.Click += NumberButton_Click;
        }

        foreach (Button opBtn in new[] { btnPlus, btnMinus, btnMultiply, btnDivide })
        {
            opBtn.Click += OperatorButton_Click;
        }

        btnDecimal.Click += btnDecimal_Click;
        btnClear.Click += btnClear_Click;
        btnEquals.Click += btnEquals_Click;
        btnBackspace.Click += btnBackspace_Click;
        btnSign.Click += btnSign_Click;
        btnPercent.Click += btnPercent_Click;

        // History Side Panel
        pnlHistory = new Panel
        {
            Name = "pnlHistory",
            BackColor = bgHistory,
            Location = new Point(380, 52),
            Size = new Size(224, 442),
            Padding = new Padding(12)
        };

        lblHistoryTitle = new Label
        {
            Name = "lblHistoryTitle",
            Text = "History",
            Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold),
            ForeColor = fgPrimary,
            Location = new Point(12, 12),
            Size = new Size(200, 26)
        };

        lstHistory = new ListBox
        {
            Name = "lstHistory",
            BackColor = bgDisplay,
            ForeColor = fgPrimary,
            BorderStyle = BorderStyle.None,
            Font = new Font("Consolas", 10F, FontStyle.Regular),
            Location = new Point(12, 44),
            Size = new Size(200, 336),
            IntegralHeight = false,
            TabStop = false
        };
        lstHistory.DoubleClick += lstHistory_DoubleClick;

        btnClearHistory = new Button
        {
            Name = "btnClearHistory",
            Text = "Clear History",
            Location = new Point(12, 390),
            Size = new Size(200, 38),
            FlatStyle = FlatStyle.Flat,
            BackColor = bgUtility,
            ForeColor = fgPrimary,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TabStop = false
        };
        btnClearHistory.FlatAppearance.BorderSize = 0;
        btnClearHistory.FlatAppearance.MouseOverBackColor = bgUtilityHover;
        btnClearHistory.Click += btnClearHistory_Click;

        pnlHistory.Controls.Add(lblHistoryTitle);
        pnlHistory.Controls.Add(lstHistory);
        pnlHistory.Controls.Add(btnClearHistory);

        // Form Settings
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = bgForm;
        ClientSize = new Size(624, 514);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "CalculatorApp — PBKK TM3";

        Controls.Add(lblTitle);
        Controls.Add(pnlDisplay);
        Controls.Add(btnClear);
        Controls.Add(btnBackspace);
        Controls.Add(btnPercent);
        Controls.Add(btnDivide);
        Controls.Add(btn7);
        Controls.Add(btn8);
        Controls.Add(btn9);
        Controls.Add(btnMultiply);
        Controls.Add(btn4);
        Controls.Add(btn5);
        Controls.Add(btn6);
        Controls.Add(btnMinus);
        Controls.Add(btn1);
        Controls.Add(btn2);
        Controls.Add(btn3);
        Controls.Add(btnPlus);
        Controls.Add(btnSign);
        Controls.Add(btn0);
        Controls.Add(btnDecimal);
        Controls.Add(btnEquals);
        Controls.Add(pnlHistory);

        ResumeLayout(false);
        PerformLayout();
    }
}
