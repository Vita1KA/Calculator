using System;
using Xunit;

namespace CalculatorApp.Tests
{
    public class CalculatorTests
    {
        private readonly Calculator calculator = new();

        [Theory]
        [InlineData("5+4", 9)]
        [InlineData("2*(3+4)", 14)]
        [InlineData("(5+3)*2", 16)]
        [InlineData("5(3)", 15)]
        [InlineData("5 + (3)(2)", 11)]
        [InlineData("2^3", 8)]
        [InlineData("2^(3+1)", 16)]
        [InlineData("-5+(-12)", -17)]
        [InlineData("-(5+4)", -9)]
        [InlineData("3+-2", 1)]
        [InlineData("3--2", 5)]
        [InlineData("10/2*3", 15)]
        [InlineData("4*(2+3*2)", 32)]
        [InlineData("(2+3)*(4+1)", 25)]
        [InlineData("0.5+0.25", 0.75)]
        [InlineData("3.14*(2+1)", 9.42)]
        public void Calculate_ValidExpressions_ReturnsCorrectResults(string expr, double expected)
        {
            double result = calculator.Calculate(expr);
            Assert.Equal(expected, Math.Round(result, 2));
        }

        [Theory]
        [InlineData("((5+3)")]
        [InlineData("5+*3")]
        [InlineData(")5+3(")]
        [InlineData("5..4+3")]
        [InlineData("2(**3)")]
        [InlineData("(5+)3")]
        [InlineData("2(3)4")]
        public void Calculate_InvalidExpressions_ThrowsException(string expr)
        {
            Assert.Throws<Exception>(() => calculator.Calculate(expr));
        }

        [Theory]
        [InlineData("5/0")]
        [InlineData("(3+2)/(4-4)")]
        public void Calculate_DivisionByZero_ThrowsDivideByZero(string expr)
        {
            Assert.Throws<DivideByZeroException>(() => calculator.Calculate(expr));
        }

        [Fact]
        public void Calculate_EmptyString_ThrowsException()
        {
            Assert.Throws<Exception>(() => calculator.Calculate(""));
        }

        [Theory]
        [InlineData("((2+3)*4)/((1+1)*2)", 5)]
        [InlineData("-(2^3)+(3*(4-1))", 1)]
        [InlineData("((2+3)*(2+3))", 25)]
        public void Calculate_ComplexExpressions_ReturnsCorrectResults(string expr, double expected)
        {
            double result = calculator.Calculate(expr);
            Assert.Equal(expected, Math.Round(result, 2));
        }
    }
}
