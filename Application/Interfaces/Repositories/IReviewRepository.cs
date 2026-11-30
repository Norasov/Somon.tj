using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces.Repositories;

public interface IReviewRepository
{
    Task<bool> AddReviewAsync(Review review);
    Task<bool> DeleteReviewAsync(Review review);
    Task<PagedResult<Review>> GetReviewsAsync(int adId, ReviewFilter filter);
    Task<Review?> GetReviewAsync(int id);
    Task<(double AverageRating, int ReviewsCount)> GetAdRatingAsync(int adId);
}
