using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Talabat.Application.DTOs;

namespace Talabat.Application.Features.products.Query.GetAll
{
    public class GetAllProductsQuery : IRequest<List<ProductDto>>
    {
    }
}
