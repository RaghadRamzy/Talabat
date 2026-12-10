using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.products.Command.Update
{
    public class UpdateProductCommandHandler
       : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IGenericRepository<Product> _productRepository;

        public UpdateProductCommandHandler(
            IGenericRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<bool> Handle(
            UpdateProductCommand request,
            CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.Id);

            if (product == null)
                return false;

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.PictureUrl = request.PictureUrl;
            product.IsAvailable = request.IsAvailable;
            product.RestaurantId = request.RestaurantId;
            product.CategoryId = request.CategoryId;

            _productRepository.Update(product);
            await _productRepository.SaveAsync();

            return true;
        }
    }
}
