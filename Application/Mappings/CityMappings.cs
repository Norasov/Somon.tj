using Application.DTOs.CityDtos;
using Domain.Models;

namespace Application.Mappings;

public static class CityMappings
{
    public static CityDto ToDto(this City c) => new()
    {
        Id = c.Id,
        Name = c.Name
    };
}
