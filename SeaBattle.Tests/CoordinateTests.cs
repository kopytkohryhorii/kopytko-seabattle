using SeaBattle.Logic.Game;

namespace SeaBattle.Tests;

public class CoordinateTests
{
    [Theory]
    [InlineData("A1", 0, 0)]
    [InlineData("b7", 6, 1)]
    [InlineData(" J10 ", 9, 9)]
    public void TryParse_ValidText_ReturnsCoordinate(string text, int row, int column)
    {
        bool ok = Coordinate.TryParse(text, 10, out Coordinate coordinate);

        Assert.True(ok);
        Assert.Equal(new Coordinate(row, column), coordinate);
    }

    [Theory]
    [InlineData("")]
    [InlineData("K1")]
    [InlineData("A0")]
    [InlineData("A11")]
    [InlineData("1A")]
    [InlineData("AB")]
    public void TryParse_InvalidText_ReturnsFalse(string text)
    {
        Assert.False(Coordinate.TryParse(text, 10, out _));
    }

    [Fact]
    public void ToString_ReturnsLetterAndNumber()
    {
        Assert.Equal("C5", new Coordinate(4, 2).ToString());
    }
}
