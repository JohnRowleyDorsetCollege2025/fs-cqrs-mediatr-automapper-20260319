using AutoMapper;
using CqrsDemo.Api.Features.Products.Commands.CreateProduct;
using CqrsDemo.Api.Features.Products.Commands.UpdateProduct;
using CqrsDemo.Api.Features.Products.DTOs;
using CqrsDemo.Api.Models;

namespace CqrsDemo.Api.Features.Products.Mappings;

/// <summary>
/// AutoMapper profile that defines how objects are converted between layers.
///
/// Profiles group related mappings together. AutoMapper scans assemblies for
/// all Profile subclasses and registers them automatically — no manual wiring.
/// </summary>
public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        // ── Query-side (Read) ───────────────────────────────────────────────
        // Domain entity  →  DTO for API response
        CreateMap<Product, ProductDto>();

        // ── Command-side (Write) ────────────────────────────────────────────
        // CreateProductCommand  →  new Product entity
        CreateMap<CreateProductCommand, Product>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())          // DB assigns the Id
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());  // Set manually in handler

        // UpdateProductCommand  →  existing Product entity (used with Map(src, dest))
        // ForAllMembers + condition skips overwriting navigation properties we didn't touch.
        CreateMap<UpdateProductCommand, Product>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
    }
}
