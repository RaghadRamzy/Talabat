using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Talabat.Application.Features.categories.Command.Delete

{
    public class DeleteCategoryCommand : IRequest<bool>
    {
        public int Id { get; set; }

        public DeleteCategoryCommand(int id)
        {
            Id = id;
        }
    }
}
