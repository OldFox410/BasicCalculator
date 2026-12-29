using BasicCalculator.Application.Tree;
using BasicCalculator.Application.Tree.Abstractions;

namespace BasicCalculator.Application.Tokenisation;

public class ValueToken : NodeToken
{
    public double Value;

    public override ITreeNode TokenNodeFactory() => new ValueNode() { Value = Value };

    public override string ToString()
    {
        return Value.ToString();
    }

    public ValueToken Clone() => new ValueToken() { Value = Value };
}
