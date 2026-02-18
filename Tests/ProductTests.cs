using System;
using ProductCatalogApi.Models;
using Xunit;

namespace ProductCatalogApi.Tests
{
    public class ProductTests
    {
        [Fact]
        public void Product_Creation_With_Zero_Price_Should_Throw()
        {
            // Arrange
            var name = "Produto Teste";
            var price = 0m;
            var description = "Descrição";
            var category = "Categoria";

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() =>
                new Product(name, price, description, category)
            );
            Assert.Equal("Preço deve ser maior que zero.", ex.Message);
        }

        [Fact]
        public void Product_Creation_With_Valid_Price_Should_Not_Throw()
        {
            // Arrange
            var name = "Produto Teste";
            var price = 10m;
            var description = "Descrição";
            var category = "Categoria";

            // Act & Assert
            var product = new Product(name, price, description, category);
            Assert.Equal(price, product.Price);
        }
    }
}
