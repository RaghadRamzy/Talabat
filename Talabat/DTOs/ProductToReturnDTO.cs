using Windows.ApplicationModel.Store;

namespace Talabat.Api.DTOs
{
    public class ProductToReturnDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string PictureUrl { get; set; }
        public string ProductType { get; set; }
        public int ProductTypeId { get; set; } 

        public string ProductBrand { get; set; }// now it is not a navigational property, it just a string to hold the name of brand.
        public int ProductBrandId { get; set; } 
    }
}
