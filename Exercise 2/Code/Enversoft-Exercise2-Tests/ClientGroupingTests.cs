using Xunit;
using System.Collections.Generic;
using System.Linq;
using Enversoft_Exercise2.Models;

public class ClientGroupingTests
{
    [Fact]
    public void Should_GroupClientsByLastName()
    {
        // Arrange
        var clients = new List<ClientModel>
        {
            new ClientModel { FirstName = "John", LastName = "Smith" },
            new ClientModel { FirstName = "Jane", LastName = "Smith" },
            new ClientModel { FirstName = "Bob", LastName = "Jones" }
        };

        // Act
        var grouped = clients
            .GroupBy(c => c.LastName)
            .Select(g => new
            {
                LastName = g.Key,
                Count = g.Count()
            })
            .ToList();

        // Assert
        Assert.Equal(2, grouped.First(x => x.LastName == "Smith").Count);
        Assert.Equal(1, grouped.First(x => x.LastName == "Jones").Count);
    }
}