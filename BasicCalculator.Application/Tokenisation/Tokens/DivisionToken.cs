using BasicCalculator.Application.Tokenisation.Tokens.Abstractions;
using BasicCalculator.Application.Tree;
using BasicCalculator.Application.Tree.Abstractions;

namespace BasicCalculator.Application.Tokenisation;

public class DivisionToken : BinaryOperationToken
{
    public override int LeftPower => 20;
    public override int RightPower => 21;
    public override ITreeNode TokenNodeFactory()
        => new DivisionNode() { };

    public override string ToString() => "/";
}
