using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.CityDtos;

public class UpdateCityDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
