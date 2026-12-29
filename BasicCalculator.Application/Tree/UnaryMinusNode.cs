using BasicCalculator.Application.Tree.Abstractions;

namespace BasicCalculator.Application.Tree;

public class UnaryMinusNode : UnaryOperationNode
{
    public override double Operation(double value) => -value;
}