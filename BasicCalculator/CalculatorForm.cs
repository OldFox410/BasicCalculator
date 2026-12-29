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
        Initialize();
    }

    private void Initialize()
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
    }


    private void UpdateInput()
    {
        expresstionTextBox.Text = _builder.ToString();

        resultTextBox.Text = string.Empty;
    }

    private void OnCalculatePressed()
    {
        var parser = new PrattParser(_builder);
        var tree = parser.Parse();
        var result = tree.GetResult();
        resultTextBox.Text = result.ToString();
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
}
