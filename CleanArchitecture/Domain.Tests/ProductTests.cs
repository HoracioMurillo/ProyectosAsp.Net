using Domain.Entities;
using Xunit;

namespace Domain.Tests;

public class ProductTests
{
    [Fact]
    public void CreateProduct_WithValidData_ShouldSucceed()
    {
        // Arrange & Act
        var product = new Product("Test Product", "Description", 100m, 10);

        // Assert
        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("Test Product", product.Name);
        Assert.Equal(100m, product.Price);
        Assert.True(product.IsActive);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void CreateProduct_WithInvalidPrice_ShouldThrowException(decimal price)
    {
        Assert.Throws<ArgumentException>(() =>
            new Product("Test", "Description", price, 10));
    }

    [Fact]
    public void UpdateStock_WithSufficientQuantity_ShouldReduceStock()
    {
        // Arrange
        var product = new Product("Test", "Desc", 100m, 10);

        // Act
        product.UpdateStock(-5);

        // Assert
        Assert.Equal(5, product.StockQuantity);
    }

    [Fact]
    public void UpdateStock_WithInsufficientQuantity_ShouldThrowException()
    {
        var product = new Product("Test", "Desc", 100m, 5);

        Assert.Throws<InvalidOperationException>(() => product.UpdateStock(-10));
    }
}