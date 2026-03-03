using AutoMapper;
using ECWebApi.Entities.Entities;
using ECWebApi.Repositories.Models.Product;

namespace ECWebApi.Services.Mapping;

/// <summary>
/// AutoMapper profile for product mappings.
/// </summary>
public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<Product, ProductResponse>();
    }
}
