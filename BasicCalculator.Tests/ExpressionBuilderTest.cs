using BasicCalculator.Application.Tokenisation;

namespace BasicCalculator.Tests;

public class ExpressionBuilderTest
{
    [Fact]
    public void NoContextMinusTest()
    {
        var builder = new ExpressionBuilder();

        builder.MinusNoContext();
        Assert.Equal("-", builder.ToString());
        builder.Value(12);
        Assert.Equal("- 12", builder.ToString());
        builder.MinusNoContext();
        Assert.Equal("- 12 -", builder.ToString());
        builder.MinusNoContext();
        Assert.Equal("- 12 - -", builder.ToString());
        builder.MinusNoContext();
        Assert.Equal("- 12 -", builder.ToString());
        builder.MinusNoContext();
        Assert.Equal("- 12 - -", builder.ToString());
        builder.Value(42);
        Assert.Equal("- 12 - - 42", builder.ToString());
    }

    [Fact]
    public void WrongAndCorrectExpressionsTest()
    {
        var builder = new ExpressionBuilder();

        // Empty
        Assert.False(builder.Addition());
        Assert.False(builder.Subtraction());
        Assert.False(builder.Multipilcation());
        Assert.False(builder.Division());
        Assert.False(builder.CloseBracket());

        // 12
        Assert.True(builder.Value(12));
        
        Assert.False(builder.Value(24));
        Assert.False(builder.OpenBracket());
        Assert.False(builder.UnaryMinus());

        // 12 +
        Assert.True(builder.Addition());

        Assert.False(builder.Addition());
        Assert.False(builder.Subtraction());
        Assert.False(builder.Multipilcation());
        Assert.False(builder.Division());
        Assert.False(builder.CloseBracket());

        // 12 + (
        Assert.True(builder.OpenBracket());

        Assert.False(builder.Addition());
        Assert.False(builder.Subtraction());
        Assert.False(builder.Multipilcation());
        Assert.False(builder.Division());
        Assert.False(builder.CloseBracket());
        
        // 12 + ( -
        Assert.True(builder.UnaryMinus());
        Assert.Equal("12 + ( -", builder.ToString());

        Assert.False(builder.Addition());
        Assert.False(builder.Subtraction());
        Assert.False(builder.Multipilcation());
        Assert.False(builder.Division());
        Assert.False(builder.CloseBracket());

        // 12 + (
        Assert.True(builder.UnaryMinus());
        Assert.Equal("12 + (", builder.ToString());

        // 12 + ( -
        Assert.True(builder.UnaryMinus());
        // 12 + ( - 33
        Assert.True(builder.Value(33));
        // 12 + ( - 33 )
        Assert.True(builder.CloseBracket());
        // 12 + ( - 33
        Assert.True(builder.Undo());
        // 12 + ( - 33 *
        Assert.True(builder.Multipilcation());

        Assert.False(builder.CloseBracket());
        // 12 + ( - 33 * 72
        Assert.True(builder.Value(72));
        // 12 + ( - 33 * 72 )
        Assert.True(builder.CloseBracket());
        Assert.Equal("12 + ( - 33 * 72 )", builder.ToString());

        Assert.False(builder.Value(24));
        Assert.False(builder.OpenBracket());
        Assert.False(builder.UnaryMinus());

        // 12 + ( - 33 * 72 ) / 
        Assert.True(builder.Division());
        // 12 + ( - 33 * 72 ) / 2
        Assert.True(builder.Value(2));

        Assert.Equal("12 + ( - 33 * 72 ) / 2", builder.ToString());
    }

    [Fact]
    public void BiulderValueAccumulatorTest()
    {
        var builder = new ExpressionBuilder();

        // 12
        Assert.True(builder.Digit('1'));
        Assert.True(builder.Digit('2'));

        // 12 +
        Assert.True(builder.Addition());

        // 12 + (
        Assert.True(builder.OpenBracket());

        // 12 + ( -
        Assert.True(builder.UnaryMinus());

        Assert.Equal("12 + ( -", builder.ToString());

        // 12 + ( - 32.5
        Assert.True(builder.Digit('3'));
        Assert.True(builder.Digit('2'));
        Assert.True(builder.Dot());
        Assert.True(builder.Digit('5'));

        // 12 + ( - 32.
        Assert.True(builder.Undo());
        // 12 + ( - 32
        Assert.True(builder.Undo());
        // 12 + ( - 3
        Assert.True(builder.Undo());
        // 12 + ( - 
        Assert.True(builder.Undo());
        Assert.False(builder.Addition());
        // 12 + ( - 3.9
        Assert.True(builder.Digit('3'));
        Assert.True(builder.Dot());
        Assert.True(builder.Digit('9'));

        // 12 + ( - 3.9 )
        Assert.True(builder.CloseBracket());
        // 12 + ( - 3.9
        Assert.True(builder.Undo());
        // 12 + ( - 3.9 *
        Assert.True(builder.Multipilcation());
        // 12 + ( - 3.9 * 7.2
        Assert.True(builder.Digit('7'));
        Assert.True(builder.Dot());
        Assert.True(builder.Digit('2'));

        // 12 + ( - 3.9
        Assert.True(builder.Undo());
        Assert.True(builder.Undo());
        Assert.True(builder.Undo());
        Assert.True(builder.Undo());

        Assert.True(builder.Subtraction());
        Assert.True(builder.Digit('0'));
        Assert.True(builder.Dot());
        Assert.True(builder.Digit('1'));

        // 12 + ( - 3.9 - 0.1 )
        Assert.True(builder.CloseBracket());
        Assert.Equal("12 + ( - 3.9 - 0.1 )", builder.ToString());
        // 12 + ( - 3.9 - 0.1 ) / 
        Assert.True(builder.Division());
        // 12 + ( - 3.9 - 0.1 ) / 2
        Assert.True(builder.Value(2));

        Assert.Equal("12 + ( - 3.9 - 0.1 ) / 2", builder.ToString());
    }

    [Fact]
    public void NestedBracketsUndoTest()
    {
        var builder = new ExpressionBuilder();

        Assert.False(builder.Undo());
        Assert.False(builder.CloseBracket());

        Assert.True(builder.OpenBracket());
        Assert.True(builder.OpenBracket());
        Assert.True(builder.Value(12));

        Assert.True(builder.CloseBracket());
        Assert.True(builder.CloseBracket());
        Assert.False(builder.CloseBracket());

        Assert.Equal("( ( 12 ) )", builder.ToString());

        Assert.True(builder.Undo());
        Assert.True(builder.Undo());

        Assert.Equal("( ( 12", builder.ToString());

        Assert.True(builder.CloseBracket());
        Assert.True(builder.CloseBracket());
        Assert.False(builder.CloseBracket());

        Assert.True(builder.Undo());
        Assert.True(builder.Undo());
        Assert.True(builder.Undo());
        Assert.True(builder.Undo());

        Assert.Equal("(", builder.ToString());

        Assert.True(builder.Value(42));
        Assert.True(builder.CloseBracket());
        Assert.False(builder.CloseBracket());

        Assert.Equal("( 42 )", builder.ToString());

        Assert.True(builder.Undo());
        Assert.True(builder.Undo());
        Assert.True(builder.Undo());

        Assert.False(builder.Undo());
        Assert.False(builder.CloseBracket());
        Assert.Equal("", builder.ToString());
    }
}
