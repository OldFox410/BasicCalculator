using BasicCalculator.Application.Tokenisation.Tokens;
using BasicCalculator.Application.Tokenisation.Tokens.Abstractions;

namespace BasicCalculator.Application.Tokenisation;

public class ExpressionBuilder
{
    private int _openedBrackets = 0;
    private readonly List<Token> _tokens = new List<Token>();

    private bool ExpectsOperand() 
        => _tokens.LastOrDefault()
            is null
            or BinaryOperationToken
            or UnaryOperationToken
            or OpenedBracketToken;

    private bool ExpectsOperator()
        => _tokens.LastOrDefault()
            is ValueAccumulatorToken
            or ValueToken
            or ClosedBracketToken;

    private bool TryAddBinary<T>()
        where T : BinaryOperationToken, new()
    {
        if(!ExpectsOperator())
            return false;

        _tokens.Add(new T());
        return true;
    }

    public bool Clear() 
    {
        _tokens.Clear();
        _openedBrackets = 0;
        return true;
    }

    public bool Addition() => TryAddBinary<AdditionToken>();

    public bool Subtraction() => TryAddBinary<SubtractionToken>();

    public bool Multipilcation() => TryAddBinary<MultipilcationToken>();

    public bool Division() => TryAddBinary<DivisionToken>();

    public bool UnaryMinus()
    {
        if (!ExpectsOperand())
            return false;

        if (_tokens.LastOrDefault() is UnaryMinusToken)
            Undo();
        else
            _tokens.Add(new UnaryMinusToken());

        return true;
    }

    public bool MinusNoContext()
    {
        if (ExpectsOperator())
            Subtraction();
        else
            UnaryMinus();

        return true;
    }

    public bool Value(double number)
    {
        if (!ExpectsOperand())
            return false;

        _tokens.Add(new ValueToken() { Value = number });
        return true;
    }

    public bool Digit(char c)
    {
        ValueAccumulatorToken? currentToken;
        var last = _tokens.LastOrDefault();
        if (last != null && last is ValueAccumulatorToken valueToken)
        {
            currentToken = valueToken;
        } else
        {
            if (!ExpectsOperand())
                return false;

            _tokens.Add(currentToken = new());
        }

        currentToken.AddDigit(c);

        return true;
    }

    public bool Dot()
    {
        var lastToken = _tokens.LastOrDefault();
        if (lastToken == null
            || lastToken is not ValueAccumulatorToken valueToken)
            return false;

        return valueToken.AddDot();
    }

    public bool OpenBracket()
    {
        if (!ExpectsOperand())
            return false;

        _tokens.Add(new OpenedBracketToken());
        _openedBrackets++;
        return true;
    }

    public bool CloseBracket()
    {
        if (!ExpectsOperator() || _openedBrackets == 0)
            return false;

        _tokens.Add(new ClosedBracketToken());
        _openedBrackets--;
        return true;
    }

    public bool Undo()
    {
        if (_tokens.Count == 0)
            return false;

        switch (_tokens.LastOrDefault())
        {
            case ValueAccumulatorToken valueToken:
                if (!valueToken.RemoveLast())
                    goto default;
                return true;
            case OpenedBracketToken:
                _openedBrackets--;
                goto default;
            case ClosedBracketToken:
                _openedBrackets++;
                goto default;
            default:
                _tokens.RemoveAt(_tokens.Count - 1);
                return true;
        }
    }

    public override string ToString()
    {
        return string.Join(' ', _tokens);
    }

    public bool IsValid()
    {
        return _tokens.Count > 0
            && _openedBrackets == 0
            && ExpectsOperator();
    }

    public List<Token> GetTokens()
    {
        var tokens = new List<Token>();

        foreach (var token in _tokens)
        {
            switch (token)
            {
                case ValueAccumulatorToken valueToken:
                    tokens.Add(valueToken.Bake());
                    break;
                case ValueToken valueToken:
                    tokens.Add(valueToken.Clone());
                    break;
                default:
                    tokens.Add(token);
                    break;
            }
        }

        return tokens;
    }
}