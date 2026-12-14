using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.categories.Command.Update
{
    public class UpdateCategoryCommandHandler
       : IRequestHandler<UpdateCategoryCommand, bool>
    {
        private readonly IGenericRepository<Category> _categoryRepository;

        public UpdateCategoryCommandHandler(
            IGenericRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<bool> Handle(
         UpdateCategoryCommand request,
         CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id);

            if (category == null)
                return false;

            category.Name = request.Name;
            category.Description = request.Description;

            _categoryRepository.Update(category);
            await _categoryRepository.SaveAsync();

            return true;
        }
    }
}
