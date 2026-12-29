using BasicCalculator.Application.Tree.Abstractions;

namespace BasicCalculator.Application.Tree;

public class DivisionNode : BinaryOperationNode
{

    public override double Operation(double A, double B) => B != 0d ? A / B : throw new DivideByZeroException();
}
