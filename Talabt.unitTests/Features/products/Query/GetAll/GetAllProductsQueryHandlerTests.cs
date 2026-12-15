using Talabat.Application.Features.products.Query.GetAll;
using Talabat.Application.Interfaces;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using Talabat.Application;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.products.Query.GetAll
{
    public class GetAllProductsQueryHandlerTests
    {
        private readonly Mock<IGenericRepository<Product>> _mockRepository;

        private readonly GetAllProductsQueryHandler _handler;

        public GetAllProductsQueryHandlerTests()
        {
            _mockRepository = new Mock<IGenericRepository<Product>>();

            _handler = new GetAllProductsQueryHandler(
                _mockRepository.Object);
        }

        [Fact]
        public async Task Handle_ShouldReturnOnlyAvailableProducts()
        {
            // Arrange
            var products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "Pizza",
                Description = "Cheese Pizza",
                Price = 100,
                PictureUrl = "pizza.jpg",
                IsAvailable = true
            },

            new Product
            {
                Id = 2,
                Name = "Burger",
                Description = "Beef Burger",
                Price = 150,
                PictureUrl = "burger.jpg",
                IsAvailable = false
            }
        };

            _mockRepository
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(products);

            // Act
            var result = await _handler.Handle(
                new GetAllProductsQuery(),
                CancellationToken.None);

            // Assert
            Assert.Single(result);

            Assert.Equal("Pizza", result[0].Name);

            Assert.True(result[0].IsAvailable);

            _mockRepository.Verify(
                repo => repo.GetAllAsync(),
                Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyList_WhenNoProductsExist()
        {
            // Arrange
            var products = new List<Product>();

            _mockRepository
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(products);

            // Act
            var result = await _handler.Handle(
                new GetAllProductsQuery(),
                CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            _mockRepository.Verify(
                repo => repo.GetAllAsync(),
                Times.Once);
        }
    }
}
