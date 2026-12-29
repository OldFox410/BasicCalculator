using BasicCalculator.Application;
using BasicCalculator.Application.Tokenisation;

namespace BasicCalculator;

public partial class CalculatorForm : Form
{
    private Dictionary<char, Button> _numberButtons;
    private Dictionary<Func<bool>, Button> _operationButtons;
    private ExpressionBuilder _builder;

    public CalculatorForm()
    {
        _builder = new ExpressionBuilder();

        InitializeComponent();
        InitializeUI();
        InitializeEvents();
    }

    #region UI

    const int expressionHeight = 30;
    const int resultHeight = 40;

    const int padding = 6;
    const int spacing = 4;
    const int buttonSize = 60;

    const int width = padding * 2 + buttonSize * 4 + spacing * 3;
    const int buttonsTop = padding
        + expressionHeight + spacing
        + resultHeight + spacing;
    const int height = buttonsTop + buttonSize * 5 + spacing * 4 + padding;

    private Button CreateButton(string name, string text, int column, int row)
    {

        var button = new Button
        {
            Name = name,
            Text = text,
            Location = new Point(
                padding + column * (buttonSize + spacing),
                buttonsTop + row * (buttonSize + spacing)),
            Size = new Size(buttonSize, buttonSize),
            TabIndex = 2 + row * 4 + column,
            UseVisualStyleBackColor = true
        };

        Controls.Add(button);
        return button;
    }

    private void InitializeUI()
    {
        SuspendLayout();

        // Expression
        expresstionTextBox = new TextBox
        {
            Name = nameof(expresstionTextBox),
            Location = new Point(padding, padding),
            AutoSize = false,
            Size = new Size(width - padding * 2, expressionHeight),
            Font = new Font("Segoe UI", 12F),
            TabIndex = 0,
            TabStop = false,
            ReadOnly = true,
            TextAlign = HorizontalAlignment.Right
        };

        // Result
        resultTextBox = new TextBox
        {
            Name = nameof(resultTextBox),
            AutoSize = false,
            Location = new Point(padding, padding + expressionHeight + spacing),
            Size = new Size(width - padding * 2, resultHeight),
            Font = new Font("Segoe UI", 16F),
            TabIndex = 1,
            TabStop = false,
            ReadOnly = true,
            TextAlign = HorizontalAlignment.Right
        };

        Controls.Add(expresstionTextBox);
        Controls.Add(resultTextBox);

        // Row 0
        buttonClear = CreateButton(nameof(buttonClear), "C", 0, 0);
        buttonOpenBrecket = CreateButton(nameof(buttonOpenBrecket), "(", 1, 0);
        buttonCloseBracket = CreateButton(nameof(buttonCloseBracket), ")", 2, 0);
        buttonRemove = CreateButton(nameof(buttonRemove), "⌫", 3, 0);

        // Row 1
        buttonSeven = CreateButton(nameof(buttonSeven), "7", 0, 1);
        buttonEight = CreateButton(nameof(buttonEight), "8", 1, 1);
        buttonNine = CreateButton(nameof(buttonNine), "9", 2, 1);
        buttonAddition = CreateButton(nameof(buttonAddition), "+", 3, 1);

        // Row 2
        buttonFour = CreateButton(nameof(buttonFour), "4", 0, 2);
        buttonFive = CreateButton(nameof(buttonFive), "5", 1, 2);
        buttonSix = CreateButton(nameof(buttonSix), "6", 2, 2);
        buttonSubtraction = CreateButton(nameof(buttonSubtraction), "-", 3, 2);

        // Row 3
        buttonOne = CreateButton(nameof(buttonOne), "1", 0, 3);
        buttonTwo = CreateButton(nameof(buttonTwo), "2", 1, 3);
        buttonThree = CreateButton(nameof(buttonThree), "3", 2, 3);
        buttonDivision = CreateButton(nameof(buttonDivision), "/", 3, 3);

        // Row 4
        buttonZero = CreateButton(nameof(buttonZero), "0", 0, 4);
        buttonDot = CreateButton(nameof(buttonDot), ".", 1, 4);
        buttonCalculation = CreateButton(nameof(buttonCalculation), "=", 2, 4);
        buttonMultiplication = CreateButton(nameof(buttonMultiplication), "*", 3, 4);

        // CalculatorForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        KeyPreview = true;
        ClientSize = new Size(width, height);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CalculatorForm";
        Text = "Обыкновенный Калькулятор";

        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private void InitializeEvents()
    {
        _numberButtons = new Dictionary<char, Button>
        {
            {'0', buttonZero},
            {'1', buttonOne},
            {'2', buttonTwo},
            {'3', buttonThree},
            {'4', buttonFour},
            {'5', buttonFive},
            {'6', buttonSix},
            {'7', buttonSeven},
            {'8', buttonEight},
            {'9', buttonNine}
        };

        _operationButtons = new Dictionary<Func<bool>, Button>()
        {
            { _builder.Clear, buttonClear },
            { _builder.Addition, buttonAddition },
            { _builder.MinusNoContext, buttonSubtraction },
            { _builder.Division , buttonDivision },
            { _builder.Multipilcation , buttonMultiplication },
            { _builder.Dot , buttonDot },
            { _builder.OpenBracket , buttonOpenBrecket },
            { _builder.CloseBracket , buttonCloseBracket },
            { _builder.Undo , buttonRemove },
        };

        foreach(var pair in _numberButtons)
        {
            pair.Value.Click += (_, _) => OnNumberPressed(pair.Key);
        }

        foreach(var pair in _operationButtons)
        {
            pair.Value.Click += (_, _) => OnOperationPressed(pair.Key);
        }

        buttonCalculation.Click += (_, _) => OnCalculatePressed();

        KeyPreview = true;

        KeyPress += OnCalculatorKeyPress;
        KeyDown += OnCalculatorKeyDown;
    }


    private void UpdateInput()
    {
        expresstionTextBox.Text = _builder.ToString();

        expresstionTextBox.SelectionStart = expresstionTextBox.TextLength;
        expresstionTextBox.SelectionLength = 0;
        expresstionTextBox.ScrollToCaret();

        resultTextBox.Text = string.Empty;
    }

    private void OnCalculatePressed()
    {
        if (!_builder.IsValid())
        {
            MessageBox.Show("Введённое выражение невалидно.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        try
        {
            var parser = new PrattParser(_builder);
            var tree = parser.Parse();
            var result = tree.GetResult();
            resultTextBox.Text = result.ToString();
        }
        catch(Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            MessageBox.Show("Введённое выражение невалидно.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (NotImplementedException ex)
        {
            MessageBox.Show($"Функция не реализована: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (DivideByZeroException ex)
        {
            MessageBox.Show($"Выражение содержит деление на ноль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Произошла непредвиденная ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnNumberPressed(char digit)
    {
        _builder.Digit(digit);
        UpdateInput();
    }

    private void OnOperationPressed(Func<bool> operation)
    {
        operation();
        UpdateInput();
    }

    private void OnCalculatorKeyPress(object? sender, KeyPressEventArgs e)
    {
        if (_numberButtons.TryGetValue(e.KeyChar, out var button))
        {
            button.PerformClick();
            e.Handled = true;
            return;
        }

        button = e.KeyChar switch
        {
            '+' => buttonAddition,
            '-' => buttonSubtraction,
            '*' => buttonMultiplication,
            '/' => buttonDivision,
            '(' => buttonOpenBrecket,
            ')' => buttonCloseBracket,
            '.' or ',' => buttonDot,
            '=' => buttonCalculation,
            _ => null
        };

        if (button is null)
            return;

        button.PerformClick();
        e.Handled = true;
    }

    private void OnCalculatorKeyDown(object? sender, KeyEventArgs e)
    {
        var button = e.KeyCode switch
        {
            Keys.Enter => buttonCalculation,
            Keys.Back => buttonRemove,
            Keys.Delete => buttonClear,
            Keys.Escape => buttonClear,
            _ => null
        };

        if (button is null)
            return;

        e.SuppressKeyPress = true;
        button.PerformClick();
    }
}
