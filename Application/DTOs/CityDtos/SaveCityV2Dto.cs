using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.CityDtos;

public class SaveCityV2Dto
{
    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty;
}
