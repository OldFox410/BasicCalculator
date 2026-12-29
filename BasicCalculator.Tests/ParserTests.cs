using BasicCalculator.Application;
using BasicCalculator.Application.Tokenisation;

namespace BasicCalculator.Tests;

public class ParserTests
{
    private static void AssertResult(
        ExpressionBuilder builder, double expected)
    {
        var parser = new PrattParser(builder);
        var tree = parser.Parse();

        Assert.Equal(expected, tree.GetResult(), precision: 10);
    }

    [Fact]
    public void SingleValueTest()
    {
        var builder = new ExpressionBuilder();
        builder.Value(42);

        AssertResult(builder, 42);
    }

    [Fact]
    public void OperationPriorityTest()
    {
        // 2 + 3 * 4 = 14
        var builder = new ExpressionBuilder();
        builder.Value(2);
        builder.Addition();
        builder.Value(3);
        builder.Multipilcation();
        builder.Value(4);

        AssertResult(builder, 14);
    }

    [Fact]
    public void ReverseOperationPriorityTest()
    {
        // 2 * 3 + 4 = 10
        var builder = new ExpressionBuilder();
        builder.Value(2);
        builder.Multipilcation();
        builder.Value(3);
        builder.Addition();
        builder.Value(4);

        AssertResult(builder, 10);
    }

    [Fact]
    public void SubtractionAssociativityTest()
    {
        // 20 - 5 - 3 = 12
        var builder = new ExpressionBuilder();
        builder.Value(20);
        builder.Subtraction();
        builder.Value(5);
        builder.Subtraction();
        builder.Value(3);

        AssertResult(builder, 12);
    }

    [Fact]
    public void DivisionAssociativityTest()
    {
        // 24 / 4 / 2 = 3
        var builder = new ExpressionBuilder();
        builder.Value(24);
        builder.Division();
        builder.Value(4);
        builder.Division();
        builder.Value(2);

        AssertResult(builder, 3);
    }

    [Fact]
    public void EqualPriorityTest()
    {
        // 24 / 4 * 2 = 12
        var builder = new ExpressionBuilder();
        builder.Value(24);
        builder.Division();
        builder.Value(4);
        builder.Multipilcation();
        builder.Value(2);

        AssertResult(builder, 12);
    }

    [Fact]
    public void BracketPriorityTest()
    {
        // (2 + 3) * 4 = 20
        var builder = new ExpressionBuilder();
        builder.OpenBracket();
        builder.Value(2);
        builder.Addition();
        builder.Value(3);
        builder.CloseBracket();
        builder.Multipilcation();
        builder.Value(4);

        AssertResult(builder, 20);
    }

    [Fact]
    public void NestedBracketsTest()
    {
        // 2 * (3 + (4 - 1) * 5) = 36
        var builder = new ExpressionBuilder();
        builder.Value(2);
        builder.Multipilcation();
        builder.OpenBracket();
        builder.Value(3);
        builder.Addition();
        builder.OpenBracket();
        builder.Value(4);
        builder.Subtraction();
        builder.Value(1);
        builder.CloseBracket();
        builder.Multipilcation();
        builder.Value(5);
        builder.CloseBracket();

        AssertResult(builder, 36);
    }

    [Fact]
    public void UnaryMinusPriorityTest()
    {
        // -2 + 3 * 4 = 10
        var builder = new ExpressionBuilder();
        builder.UnaryMinus();
        builder.Value(2);
        builder.Addition();
        builder.Value(3);
        builder.Multipilcation();
        builder.Value(4);

        AssertResult(builder, 10);
    }

    [Fact]
    public void UnaryMinusBeforeBracketTest()
    {
        // -(2 + 3) * 4 = -20
        var builder = new ExpressionBuilder();
        builder.UnaryMinus();
        builder.OpenBracket();
        builder.Value(2);
        builder.Addition();
        builder.Value(3);
        builder.CloseBracket();
        builder.Multipilcation();
        builder.Value(4);

        AssertResult(builder, -20);
    }

    [Fact]
    public void UnaryMinusAfterBinaryOperationTest()
    {
        // 10 - (-3) = 13
        var builder = new ExpressionBuilder();
        builder.Value(10);
        builder.Subtraction();
        builder.OpenBracket();
        builder.UnaryMinus();
        builder.Value(3);
        builder.CloseBracket();

        AssertResult(builder, 13);
    }

    [Fact]
    public void FloatingPointTest()
    {
        // 1 / 10 + 2 / 10 = 0.3
        var builder = new ExpressionBuilder();
        builder.Value(1);
        builder.Division();
        builder.Value(10);
        builder.Addition();
        builder.Value(2);
        builder.Division();
        builder.Value(10);

        AssertResult(builder, 0.3);
    }

    [Fact]
    public void ComplexExpressionTest()
    {
        // 12 + (-33 * 72) / 2 = -1176
        var builder = new ExpressionBuilder();
        builder.Value(12);
        builder.Addition();
        builder.OpenBracket();
        builder.UnaryMinus();
        builder.Value(33);
        builder.Multipilcation();
        builder.Value(72);
        builder.CloseBracket();
        builder.Division();
        builder.Value(2);

        AssertResult(builder, -1176);
    }
}