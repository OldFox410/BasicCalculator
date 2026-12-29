using BasicCalculator.Application.Tree.Abstractions;

namespace BasicCalculator.Application.Tokenisation.Tokens.Abstractions;

public abstract class BinaryOperationToken : NodeToken
{
    public abstract int LeftPower { get; }
    public abstract int RightPower { get; }
}
