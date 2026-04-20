using Enversoft_Exercise2;
using Enversoft_Exercise2.Models;
using Enversoft_Exercise2.Helpers;

using Xunit;

public class AddressHelperTests
{
    [Fact]
    public void ParseAddress_ShouldSplitStreetNumberAndName()
    {
        // Arrange
        var input = "12 Main Street";

        // Act
        AddressHelper addressHelper = new AddressHelper();

        var result = addressHelper.ParseAddress(input);

        // Assert
        Assert.Equal(12, result.StreetNumber);
        Assert.Equal("Main Street", result.StreetName);
    }
}