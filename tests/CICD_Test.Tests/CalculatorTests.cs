using CICD_Test.App;

namespace CICD_Test.Tests;

public class CalculatorTests
{
    private readonly Calculator _calc = new();

    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(-1, 1, 0)]
    public void Add_ReturnsSum(double a, double b, double expected) =>
        Assert.Equal(expected, _calc.Add(a, b));

    [Fact]
    public void Subtract_ReturnsDifference() => Assert.Equal(1, _calc.Subtract(3, 2));

    [Fact]
    public void Multiply_ReturnsProduct() => Assert.Equal(12, _calc.Multiply(3, 4));

    [Fact]
    public void Divide_ReturnsQuotient() => Assert.Equal(2.5, _calc.Divide(5, 2));

    [Fact]
    public void Divide_ByZero_Throws() => Assert.Throws<DivideByZeroException>(() => _calc.Divide(1, 0));
}
