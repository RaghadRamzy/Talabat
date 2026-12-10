using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.products.Command.Delete
{
    public class DeleteProductCommandHandler:IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IGenericRepository<Product> _productRepository;

    public DeleteProductCommandHandler(
        IGenericRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);

        if (product == null)
            return false;

        _productRepository.Update(product); // soft delete 

            await _productRepository.SaveAsync();

        return true;
    }
}
    }
