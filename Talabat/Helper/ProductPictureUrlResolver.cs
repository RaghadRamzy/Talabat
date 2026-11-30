using AutoMapper;
using Talabat.Api.DTOs;
using Talabat.Domain.Entities;

namespace Talabat.Api.Helper
{
    public class ProductPictureUrlResolver : IValueResolver<Product, ProductToReturnDTO, string>
    {
        private readonly IConfiguration configuration;

        public ProductPictureUrlResolver(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public string Resolve(Product source, ProductToReturnDTO destination, string destMember, ResolutionContext context)
        {
            if(!string.IsNullOrEmpty(source.PictureUrl))
            {
                return $"{configuration["ApiUrl"]}{source.PictureUrl}"; 
            }
            return null;
        }
    }
}
