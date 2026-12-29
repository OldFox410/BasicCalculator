namespace BasicCalculator.Application.Tree.Abstractions;

public interface ITreeNode
{

    bool TryGetResult(out double result);

    double GetResult();

    bool CanGetResult();
}
