using BasicCalculator.Application.Tokenisation.Tokens.Abstractions;
using BasicCalculator.Application.Tree;
using BasicCalculator.Application.Tree.Abstractions;

namespace BasicCalculator.Application.Tokenisation.Tokens;

public class AdditionToken : BinaryOperationToken
{
    public override int LeftPower => 10;

    public override int RightPower => 11;

    public override ITreeNode TokenNodeFactory()
        => new AdditionNode() { };

    public override string ToString() => "+";
}
