using BasicCalculator.Application.Tokenisation;
using System.Globalization;

namespace BasicCalculator.Tests;

public class ValueAccumulatorTokenTest
{
    [Fact]
    public void Test1()
    {
        var token = new ValueAccumulatorToken();

        token.AddDot();
        Assert.Equal("0.", token.ToString());
        token.AddDigit('3');
        Assert.Equal("0.3", token.ToString());
        token.RemoveLast();
        token.RemoveLast();
        token.RemoveLast();

        token.AddDigit('3');
        token.AddDigit('2');
        token.AddDot();
        token.AddDigit('1');

        Assert.Equal("32.1", token.ToString());

        Assert.True(token.RemoveLast());

        Assert.Equal("32.", token.ToString());

        Assert.True(token.RemoveLast());

        Assert.Equal("32", token.ToString());

        Assert.True(token.RemoveLast());

        Assert.Equal("3", token.ToString());

        token.AddDigit('1');
        token.AddDigit('2');
        token.AddDigit('4');
        token.AddDot();
        token.AddDigit('5');
        token.AddDigit('0');
        Assert.False(token.AddDot());

        Assert.Equal("3124.50", token.ToString());

        Assert.Throws<ArgumentException>(() => token.AddDigit('a'));
        Assert.Throws<ArgumentException>(() => token.AddDigit('٥'));
        Assert.Throws<ArgumentException>(() => token.AddDigit('²'));
        Assert.Throws<ArgumentException>(() => token.AddDigit('Ⅳ'));
    }

    [Fact]
    public void EmptyAccumulatorTest()
    {
        var token = new ValueAccumulatorToken();

        Assert.False(token.RemoveLast());

        token.AddDigit('1');

        Assert.False(token.RemoveLast());
        Assert.Equal("", token.ToString());

        token.AddDot();

        Assert.Equal("0.", token.ToString());

        Assert.True(token.RemoveLast());
        Assert.Equal("0", token.ToString());

        Assert.False(token.RemoveLast());
        Assert.Equal("", token.ToString());

        Assert.False(token.RemoveLast());
    }

    [Theory]
    [InlineData("0.", 0.0)]
    [InlineData("0.003", 0.003)]
    [InlineData("3124.50", 3124.5)]
    [InlineData("00012", 12.0)]
    [InlineData("42", 42.0)]
    [InlineData(".5", 0.5)]
    public void NumericValueTest(string input, double expected)
    {
        var previousCulture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("ru-RU");

            var token = new ValueAccumulatorToken();

            foreach (var c in input)
            {
                if (c == '.')
                    token.AddDot();
                else
                    token.AddDigit(c);
            }

            Assert.Equal(expected, token.TokenNodeFactory().GetResult());
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }
}
