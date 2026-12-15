using MediatR;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.products.Command.Create
{
    public class CreateProductCommandHandlerTest 
    {
        private readonly Mock<IGenericRepository<Product>> _mockRepository;
        private readonly CreateProductCommandHandler _handler;

        public CreateProductCommandHandlerTest()
        {
            _mockRepository = new Mock<IGenericRepository<Product>>();

            _handler = new CreateProductCommandHandler(
                _mockRepository.Object);
        }

        [Fact]
        public async Task Handle_ShouldCreateProductSuccessfully()
        {
            // Arrange
            var command = new CreateProductCommand
            {
                Name = "Pizza",
                Description = "Cheese Pizza",
                Price = 100,
                PictureUrl = "pizza.jpg",
                IsAvailable = true,
                RestaurantId = 1,
                CategoryId = 2
            };

            _mockRepository
                .Setup(repo => repo.AddAsync(It.IsAny<Product>()))
                .Callback<Product>(product => product.Id = 10);

            _mockRepository
                .Setup(repo => repo.SaveAsync())
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(
                command,
                CancellationToken.None);

            // Assert
            Assert.Equal(10, result);

            _mockRepository.Verify(
                repo => repo.AddAsync(It.Is<Product>(p =>
                    p.Name == "Pizza" &&
                    p.Description == "Cheese Pizza" &&
                    p.Price == 100 &&
                    p.RestaurantId == 1 &&
                    p.CategoryId == 2)),
                Times.Once);

            _mockRepository.Verify(
                repo => repo.SaveAsync(),
                Times.Once);
        }
        [Fact]
        public async Task Handle_ShouldMapCommandPropertiesToProduct()
        {
            // Arrange
            var command = new CreateProductCommand
            {
                Name = "Burger",
                Description = "Beef Burger",
                Price = 150,
                PictureUrl = "burger.jpg",
                IsAvailable = true,
                RestaurantId = 2,
                CategoryId = 3
            };

            Product? capturedProduct = null;

            _mockRepository
                .Setup(repo => repo.AddAsync(It.IsAny<Product>()))
                .Callback<Product>(product => capturedProduct = product);

            _mockRepository
                .Setup(repo => repo.SaveAsync())
                .ReturnsAsync(1);

            // Act
            await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(capturedProduct);

            Assert.Equal(command.Name, capturedProduct.Name);
            Assert.Equal(command.Description, capturedProduct.Description);
            Assert.Equal(command.Price, capturedProduct.Price);
            Assert.Equal(command.PictureUrl, capturedProduct.PictureUrl);
            Assert.Equal(command.IsAvailable, capturedProduct.IsAvailable);
            Assert.Equal(command.RestaurantId, capturedProduct.RestaurantId);
            Assert.Equal(command.CategoryId, capturedProduct.CategoryId);
        }
    }
}
