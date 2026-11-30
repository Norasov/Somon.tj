using Application.DTOs.ReviewDtos;
using Domain.Models;

namespace Application.Mappings;

public static class ReviewMappings
{
    public static ReviewDto ToDto(this Review r) => new()
    {
        Id = r.Id,
        Rating = r.Rating,
        Comment = r.Comment,
        AuthorName = r.AuthorName,
        CreatedAt = r.CreatedAt,
        AdId = r.AdId
    };
}
