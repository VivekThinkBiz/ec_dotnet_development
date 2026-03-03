using AutoMapper;
using ECWebApi.Entities.Entities;
using ECWebApi.Repositories.Models.Product;
using ECWebApi.Repositories.Models.Category;

namespace ECWebApi.Services.Mapping;

/// <summary>
/// AutoMapper profile for product mappings.
/// </summary>
public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<Product, ProductResponse>()
            .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.ProductImages.OrderBy(p => p.SortOrder).ToList()));

        CreateMap<ProductImage, ProductImageResponse>();

        CreateMap<Category, CategoryWithProductsResponse>()
            .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Products, opt => opt.MapFrom(src =>
                src.ProductCategories
                    .Where(pc => pc.Product.IsActive)
                    .Select(pc => new ProductResponse
                    {
                        Id = pc.Product.Id,
                        Name = pc.Product.Name,
                        Slug = pc.Product.Slug,
                        Description = pc.Product.Description,
                        LongDescription = pc.Product.LongDescription,
                        Price = pc.Product.Price,
                        PriceWithoutTax = pc.Product.PriceWithoutTax,
                        PriceWithTax = pc.Product.PriceWithTax,
                        TaxPercentage = pc.Product.TaxPercentage,
                        Status = pc.Product.Status,
                        ProductCode = pc.Product.ProductCode,
                        MakerName = pc.Product.MakerName,
                        Size = pc.Product.Size,
                        IsActive = pc.Product.IsActive,
                        IsOutOfStock = pc.Product.IsOutOfStock,
                        IsLimitedQuantity = pc.Product.IsLimitedQuantity,
                        AvailableStock = pc.Product.AvailableStock,
                        AcceptanceDeadlineDate = pc.Product.AcceptanceDeadlineDate,
                        DeliveryDateRequired = pc.Product.DeliveryDateRequired,
                        CreatedAt = pc.Product.CreatedAt,
                        UpdatedAt = pc.Product.UpdatedAt,
                        Images = pc.Product.ProductImages
                            .OrderBy(p => p.SortOrder)
                            .Select(pi => new ProductImageResponse
                            {
                                Id = pi.Id,
                                ProductId = pi.ProductId,
                                ImageUrl = pi.ImageUrl,
                                ImageType = pi.ImageType,
                                SortOrder = pi.SortOrder,
                                ContentType = pi.ContentType,
                                OriginalFilename = pi.OriginalFilename,
                                CreatedAt = pi.CreatedAt
                            })
                            .ToList()
                    })
                    .ToList()));

        CreateMap<Category, CategoryListResponse>()
            .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Name));
    }
}
