using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Talabat.Application.DTOs;
using Microsoft.EntityFrameworkCore;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.products.Query.GetAll
{
    public class GetAllProductsQueryHandler
     : IRequestHandler<GetAllProductsQuery, List<ProductDto>>
    {
        private readonly IGenericRepository<Product> _productRepository; // we used the generic repository to get all products instead of using the context directly

        public GetAllProductsQueryHandler(
            IGenericRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<List<ProductDto>> Handle(
            GetAllProductsQuery request,
            CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetAllAsync();

            products = products
               .Where(p => p.IsAvailable)
               .ToList();      // filter the products to only include those that are available

            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                PictureUrl = p.PictureUrl,
                IsAvailable = p.IsAvailable
            }).ToList();
        }


        //    public async Task<List<ProductDto>> Handle( 
        //        GetAllProductsQuery request,
        //        CancellationToken cancellationToken)
        //    {
        //        return await _context.Products             // we used the context directly to get all products instead of using the generic repository
                                                            // the problem that talapat application layer should not depend on the infrastructure layer, so we should use the generic repository instead of using the context directly
        //            .Select(p => new ProductDto
        //            {
        //                Id = p.Id,
        //                Name = p.Name,
        //                Description = p.Description,
        //                Price = p.Price,
        //                PictureUrl = p.PictureUrl,
        //                IsAvailable = p.IsAvailable
        //            })
        //            .ToListAsync(cancellationToken);
        //    }
    }
}
