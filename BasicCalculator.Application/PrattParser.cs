using BasicCalculator.Application.Tokenisation;
using BasicCalculator.Application.Tokenisation.Tokens.Abstractions;
using BasicCalculator.Application.Tree.Abstractions;

namespace BasicCalculator.Application;

public class PrattParser
{
    private List<Token> _tokens;
    private int _index;
    
    public PrattParser(ExpressionBuilder builder)
    {
        if (!builder.IsValid())
            throw new ArgumentException();

        _tokens = builder.GetTokens();
    }

    public ITreeNode Parse()
    {
        _index = 0;
        var root = Parse(0);

        if (_index != _tokens.Count)
            throw new InvalidOperationException();

        return root;
    }

    private Token? Peek()
    {
        return _index < _tokens.Count ? _tokens[_index] : null;
    }

    private Token? Consume()
    {
        return _index < _tokens.Count ? _tokens[_index++] : null;
    }

    private Token? Expect<T>()
    {
        if (_tokens[_index] is T)
            return _tokens[_index++];
        return null;
    }

    private ITreeNode ParsePrefix()
    {
        var token = Consume();

        switch (token)
        {
            case ValueToken value:
                return value.TokenNodeFactory();
            case UnaryOperationToken unary:
                var node = unary.TokenNodeFactory() as UnaryOperationNode;
                if(node == null)
                    throw new NotImplementedException(unary.GetType().Name);
                node.Tail = Parse(30);
                return node;
            case OpenedBracketToken:
                var expression = Parse(0);
                Expect<ClosedBracketToken>();
                return expression;
            default: throw new InvalidOperationException("Ожидался операнд.");


        }
    }

    private ITreeNode Parse(int minBP)
    {
        var left = ParsePrefix();

        while(Peek() is BinaryOperationToken op)
        {
            if (op.LeftPower < minBP)
                break;

            Consume();

            var right = Parse(op.RightPower);

            var binaryNode = op.TokenNodeFactory() as BinaryOperationNode;

            if (binaryNode == null)
                throw new NotImplementedException(op.GetType().Name);

            binaryNode.Left = left;
            binaryNode.Right = right;

            left = binaryNode;
        }

        return left;
    }
}
