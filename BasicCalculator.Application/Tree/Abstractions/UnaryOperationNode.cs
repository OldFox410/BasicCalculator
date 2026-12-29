namespace BasicCalculator.Application.Tree.Abstractions;

public abstract class UnaryOperationNode : ITreeNode
{
    public ITreeNode? Tail { get; set; }

    public bool CanGetResult()
    {
        return Tail != null;
    }

    public double GetResult()
    {
        if(!CanGetResult())
            throw new InvalidOperationException();

        return Operation(Tail!.GetResult());
    }

    public bool TryGetResult(out double result)
    {
        if(!CanGetResult()
            || !Tail!.TryGetResult(out var inner))
        {
            result = default;
            return false;
        }

        result = Operation(inner);
        return true;
    }

    public abstract double Operation(double value);
}
