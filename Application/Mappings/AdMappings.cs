using Application.DTOs.AdDtos;
using Domain.Models;

namespace Application.Mappings;

public static class AdMappings
{
    public static AdDto ToDto(this Ad a) => new()
    {
        Id = a.Id,
        Title = a.Title,
        Description = a.Description,
        Price = a.Price,
        Status = a.Status,
        ViewsCount = a.ViewsCount,
        CreatedAt = a.CreatedAt,
        CategoryId = a.CategoryId,
        CategoryName = a.Category.Name,
        CityId = a.CityId,
        CityName = a.City.Name
    };

    public static AdDetailsDto ToDetailsDto(this Ad a) => new()
    {
        Id = a.Id,
        Title = a.Title,
        Description = a.Description,
        Price = a.Price,
        Status = a.Status,
        ViewsCount = a.ViewsCount,
        CreatedAt = a.CreatedAt,
        CategoryId = a.CategoryId,
        CategoryName = a.Category.Name,
        CityId = a.CityId,
        CityName = a.City.Name,
        SellerName = a.SellerName,
        SellerPhone = a.SellerPhone
    };
}
