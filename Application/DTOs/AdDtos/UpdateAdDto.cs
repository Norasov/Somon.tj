using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.AdDtos;

public class UpdateAdDto
{
    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Range(0, 1_000_000_000)]
    public decimal Price { get; set; }

    [Required, MaxLength(100)]
    public string SellerName { get; set; } = string.Empty;

    [Required, Phone, MaxLength(20)]
    public string SellerPhone { get; set; } = string.Empty;

    [Range(1, int.MaxValue)] public int CategoryId { get; set; }
    [Range(1, int.MaxValue)] public int CityId { get; set; }
}
