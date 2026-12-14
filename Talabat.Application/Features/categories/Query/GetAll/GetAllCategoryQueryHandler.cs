using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Talabat.Application.DTOs;
using Microsoft.EntityFrameworkCore;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.categories.Query.GetAll
{
    public class GetAllCategoryQueryHandler
     : IRequestHandler<GetAllCategoryQuery, List<CategoryDto>>
    {
        private readonly IGenericRepository<Category> _categoryRepository; 
        public GetAllCategoryQueryHandler(
            IGenericRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<List<CategoryDto>> Handle(
            GetAllCategoryQuery request,
            CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetAllAsync();

            return categories.Select(c => new CategoryDto
            {
                Name = c.Name,
                Description = c.Description
            }).ToList();
        }
                
    }
}
