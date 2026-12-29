using BasicCalculator.Application.Tree.Abstractions;

namespace BasicCalculator.Application.Tree;

public class DivisionNode : BinaryOperationNode
{

    public override double Operation(double A, double B) => A / B;
}
