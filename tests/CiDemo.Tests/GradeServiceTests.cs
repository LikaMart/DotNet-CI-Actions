using CiDemo;

namespace CiDemo.Tests;

public class GradeServiceTests
{
    private readonly GradeService _service = new();

    [Fact]
    public void Average_ReturnsMean()
    {
        Assert.Equal(80, _service.Average(new[] { 70, 80, 90 }));
    }

    [Fact]
    public void Average_EmptyList_Throws()
    {
        Assert.Throws<ArgumentException>(() => _service.Average(Array.Empty<int>()));
    }

    [Theory]
    [InlineData(95, "A")]
    [InlineData(85, "B")]
    [InlineData(75, "C")]
    [InlineData(65, "D")]
    [InlineData(55, "E")]
    [InlineData(30, "F")]
    public void GetGrade_ReturnsLetter(int score, string expected)
    {
        Assert.Equal(expected, _service.GetGrade(score));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void GetGrade_OutOfRange_Throws(int score)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _service.GetGrade(score));
    }
}
