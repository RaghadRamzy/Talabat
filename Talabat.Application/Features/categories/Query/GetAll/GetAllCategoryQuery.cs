using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.DTOs;

namespace Talabat.Application.Features.categories.Query.GetAll
{
    public class GetAllCategoryQuery : IRequest<List<CategoryDto>>
    {
    }
}
