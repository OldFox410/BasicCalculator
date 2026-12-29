namespace BasicCalculator.Application.Tree.Abstractions;

public abstract class BinaryOperationNode : ITreeNode
{
    public ITreeNode? Left { get; set; }
    public ITreeNode? Right { get; set; }

    public double GetResult()
    {
        if (!CanGetResult())
            throw new InvalidOperationException();

        return Operation(Left!.GetResult(), Right!.GetResult());
    }

    public bool CanGetResult()
    {
        return Left != null && Right != null;
    }

    public abstract double Operation(double A, double B);

    public bool TryGetResult(out double result)
    {
        if (!CanGetResult()
            || !Left!.TryGetResult(out var left)
            || !Right!.TryGetResult(out var right))
        {
            result = default;
            return false;
        }

        result = Operation(left, right);
        return true;
    }
}
