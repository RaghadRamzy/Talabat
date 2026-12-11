using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Core.Entities;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Features.categories.Command.Delete
{
    public class DeleteCategoryCommandHandler:IRequestHandler<DeleteCategoryCommand, bool>
{
    private readonly IGenericRepository<Category> _categoryRepository;

    public DeleteCategoryCommandHandler(
        IGenericRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

        public async Task<bool> Handle(
          DeleteCategoryCommand request,
          CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id);

            if (category == null)
                return false;

            _categoryRepository.Delete(category);
            await _categoryRepository.SaveAsync();

            return true;
        }
    }
    }
