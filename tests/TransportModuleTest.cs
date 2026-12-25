using app;

namespace tests;

public class TransportModuleTest
{
    [Fact]
    public void Test_CalculateCost_ReturnsCorrectCost()
    {
        // Arrange

        int[,] tariffs =
        {
            { 5, 5 },
            { 5, 5 },
        };
        int[,] plans =
        {
            { 10, 0 },
            { 0, 10 },
        };

        int expected = 100;

        // Act
        var actual = TransportModule.CalculateCost(tariffs, plans);

        // Assert
        Assert.Equal(expected, actual);
    }
}
