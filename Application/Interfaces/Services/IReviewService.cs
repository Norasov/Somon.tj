using Application.DTOs.ReviewDtos;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces.Services;

public interface IReviewService
{
    Task<GenericResponse<bool>> AddReviewAsync(CreateReviewDto createReviewDto);
    Task<GenericResponse<bool>> DeleteReviewAsync(int id);
    Task<PagedResponse<List<ReviewDto>>> GetReviewsAsync(int adId, ReviewFilter filter);
    Task<GenericResponse<ReviewDto>> GetReviewAsync(int id);
    Task<GenericResponse<AdRatingDto>> GetAdRatingAsync(int adId);
}
