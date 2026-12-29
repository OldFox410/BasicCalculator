using BasicCalculator.Application.Tree.Abstractions;

namespace BasicCalculator.Application.Tokenisation;

public abstract class NodeToken : Token {
    public abstract ITreeNode TokenNodeFactory();
}
