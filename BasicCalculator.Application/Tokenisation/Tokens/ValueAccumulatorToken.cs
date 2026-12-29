using BasicCalculator.Application.Tree;
using BasicCalculator.Application.Tree.Abstractions;
using System.Globalization;

namespace BasicCalculator.Application.Tokenisation;

public class ValueAccumulatorToken : NodeToken
{
    private List<char> _symbols = new();
    private bool _hasDot;
    private static char _dot = '.';
    private static char _zero = '0';

    public override ITreeNode TokenNodeFactory() => new ValueNode() { Value = ToNumber() };

    public void AddDigit(char digit)
    {
        if (!char.IsAsciiDigit(digit))
            throw new ArgumentException(nameof(digit));

        _symbols.Add(digit);
    }

    public bool AddDot()
    {
        if (_hasDot)
            return false;

        if (_symbols.Count == 0)
            _symbols.Add(_zero);

        _symbols.Add(_dot);
        _hasDot = true;
        return true;
    }

    /// <returns>True, если после выполнения остались символы.</returns>
    public bool RemoveLast()
    {
        if(_symbols.Count == 0)
            return false;

        var last = _symbols.Last();

        if(last == _dot)
            _hasDot = false;

        _symbols.RemoveAt(_symbols.Count - 1);

        return HasContent();
    }

    public bool HasContent()
    {
        return _symbols.Count > 0;
    }

    private double ToNumber()
    {
        return double.Parse(string.Join(string.Empty, _symbols), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
    }

    public override string ToString() 
        => string.Join(string.Empty, _symbols);

    public ValueToken Bake() => new ValueToken() { Value = ToNumber() };

    public ValueAccumulatorToken Clone() 
        => new ValueAccumulatorToken()
        {
            _hasDot = _hasDot,
            _symbols = _symbols.ToList()
        };
}
