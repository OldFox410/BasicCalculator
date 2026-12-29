using BasicCalculator.Application.Tree.Abstractions;

namespace BasicCalculator.Application.Tokenisation;

public class ClosedBracketToken : Token {

    public override string ToString() => ")";
}