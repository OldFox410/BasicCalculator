using BasicCalculator.Application.Tree.Abstractions;

namespace BasicCalculator.Application.Tree;

public class ValueNode : ITreeNode
{
    public double Value { get; set; } = default;

    public bool CanGetResult()
    {
        return true;
    }

    public double GetResult()
    {
        return Value;
    }

    public bool TryGetResult(out double result)
    {
        result = Value;
        return true;
    }
}