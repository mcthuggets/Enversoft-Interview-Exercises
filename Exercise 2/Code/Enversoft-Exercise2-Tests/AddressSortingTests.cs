using Xunit;
using System.Collections.Generic;
using System.Linq;
using Enversoft_Exercise2.Models;

public class AddressSortingTests
{
    [Fact]
    public void Should_OrderAddresses_ByStreetName()
    {
        // Arrange
        var addresses = new List<AddressModel>
        {
            new AddressModel { StreetNumber = 45, StreetName = "Oak Road" },
            new AddressModel { StreetNumber = 12, StreetName = "Main Street" },
            new AddressModel { StreetNumber = 7, StreetName = "Apple Lane" }
        };

        // Act
        var ordered = addresses
            .OrderBy(a => a.StreetName)
            .ThenBy(a => a.StreetNumber)
            .ToList();

        // Assert
        Assert.Equal("Apple Lane", ordered.First().StreetName);
        Assert.Equal("Oak Road", ordered.Last().StreetName);
    }
}