using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.DTOs;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.categories.Query.GetById
{
    public class GetCategoryByIdQueryHandler
      : IRequestHandler<GetCategoryByIdQuery, CategoryDto?>
    {
        private readonly IGenericRepository<Category> _categoryRepository;

        public GetCategoryByIdQueryHandler(
            IGenericRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }


        public async Task<CategoryDto?> Handle(
            GetCategoryByIdQuery request,
            CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id);

            if (category == null)
                return null;

            return new CategoryDto
            {
                Name = category.Name,
                Description = category.Description
            };
        }
    }
}
