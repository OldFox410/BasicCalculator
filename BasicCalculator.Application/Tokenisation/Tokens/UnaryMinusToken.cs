using BasicCalculator.Application.Tree;
using BasicCalculator.Application.Tree.Abstractions;

namespace BasicCalculator.Application.Tokenisation;

public class UnaryMinusToken : UnaryOperationToken
{
    public override ITreeNode TokenNodeFactory()
        => new UnaryMinusNode() { };

    public override string ToString() => "-";
}
