using BasicCalculator.Application.Tokenisation.Tokens.Abstractions;
using BasicCalculator.Application.Tree;
using BasicCalculator.Application.Tree.Abstractions;

namespace BasicCalculator.Application.Tokenisation;

public class SubtractionToken : BinaryOperationToken
{
    public override int LeftPower => 10;

    public override int RightPower => 11;

    public override ITreeNode TokenNodeFactory()
        => new SubtractionNode() { };

    public override string ToString() => "-";
}
