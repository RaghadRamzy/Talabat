using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.products.Command.Create
{
    public class CreateProductCommandHandler: IRequestHandler<CreateProductCommand, int>
{
    private readonly IGenericRepository<Product> _productRepository;

        public CreateProductCommandHandler(
            IGenericRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<int> Handle(
            CreateProductCommand request,
            CancellationToken cancellationToken)
        {
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                PictureUrl = request.PictureUrl,
                IsAvailable = request.IsAvailable,
                RestaurantId = request.RestaurantId,
                CategoryId = request.CategoryId
            };

            await _productRepository.AddAsync(product);
            await _productRepository.SaveAsync();

            return product.Id;
        }
    }
    }
