using Application.DTOs.CategoryDtos;
using Domain.Models;

namespace Application.Mappings;

public static class CategoryMappings
{
    public static CategoryDto ToDto(this Category c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        ParentCategoryId = c.ParentCategoryId
    };
}
