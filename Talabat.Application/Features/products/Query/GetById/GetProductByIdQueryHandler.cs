using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.DTOs;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.products.Query.GetById
{
    public class GetProductByIdQueryHandler
      : IRequestHandler<GetProductByIdQuery, ProductDto?>
    {
        private readonly IGenericRepository<Product> _productRepository;

        public GetProductByIdQueryHandler(
            IGenericRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductDto?> Handle(
            GetProductByIdQuery request,
            CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.Id);

            if (product == null)
                return null;

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                PictureUrl = product.PictureUrl,
                IsAvailable = product.IsAvailable
            };
        }
    }
}
