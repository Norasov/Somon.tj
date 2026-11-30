using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.ReviewDtos;

public class CreateReviewDto
{
    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(500)]
    public string? Comment { get; set; }

    [Required, MaxLength(100)]
    public string AuthorName { get; set; } = string.Empty;

    [Range(1, int.MaxValue)] public int AdId { get; set; }
}
