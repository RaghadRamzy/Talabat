using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.categories.Command.Create
{
    public class CreateCategoryCommandHandler: IRequestHandler<CreateCategoryCommand, int>
{
    private readonly IGenericRepository<Category> _categoryRepository;

        public CreateCategoryCommandHandler(
            IGenericRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<int> Handle(
            CreateCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var category = new Category
            {
                Name = request.Name,
                Description = request.Description
            };

            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveAsync();

            return category.Id;
        }
    }
    }
