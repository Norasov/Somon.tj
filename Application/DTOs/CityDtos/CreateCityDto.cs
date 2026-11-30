using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.CityDtos;

public class CreateCityDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
