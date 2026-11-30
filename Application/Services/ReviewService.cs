using Application.DTOs.ReviewDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappings;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Services;

public class ReviewService(
    IReviewRepository repository,
    IAdRepository adRepository) : IReviewService
{
    private readonly IReviewRepository _repository = repository;
    private readonly IAdRepository _adRepository = adRepository;

    public async Task<GenericResponse<bool>> AddReviewAsync(CreateReviewDto createReviewDto)
    {
        if (!await _adRepository.AdExistsAsync(createReviewDto.AdId))
            return GenericResponse<bool>.Fail("Нет объявления с таким идентификатором.", 404);

        Review review = new()
        {
            Rating = createReviewDto.Rating,
            Comment = createReviewDto.Comment?.Trim(),
            AuthorName = createReviewDto.AuthorName.Trim(),
            AdId = createReviewDto.AdId
        };

        var add = await _repository.AddReviewAsync(review);
        if (!add)
            return GenericResponse<bool>.Fail("Не удалось добавить.");

        return GenericResponse<bool>.Ok(add, "Created", 201);
    }

    public async Task<GenericResponse<bool>> DeleteReviewAsync(int id)
    {
        var review = await _repository.GetReviewAsync(id);
        if (review is null)
            return GenericResponse<bool>.Fail("Нет отзыва с таким идентификатором.", 404);

        var deleted = await _repository.DeleteReviewAsync(review);
        if (!deleted)
            return GenericResponse<bool>.Fail("Не удалось удалить.");

        return GenericResponse<bool>.Ok(deleted);
    }

    public async Task<PagedResponse<List<ReviewDto>>> GetReviewsAsync(int adId, ReviewFilter filter)
    {
        if (filter.Page < 1) filter.Page = 1;
        if (filter.PageSize < 1) filter.PageSize = 10;
        if (filter.PageSize > 50) filter.PageSize = 50;

        if (!await _adRepository.AdExistsAsync(adId))
            return PagedResponse<List<ReviewDto>>.Fail("Нет объявления с таким идентификатором.", 404);

        var result = await _repository.GetReviewsAsync(adId, filter);

        return PagedResponse<List<ReviewDto>>.Create(
            result.Data.Select(r => r.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<GenericResponse<ReviewDto>> GetReviewAsync(int id)
    {
        var review = await _repository.GetReviewAsync(id);
        if (review is null)
            return GenericResponse<ReviewDto>.Fail("Нет отзыва с таким идентификатором.", 404);

        return GenericResponse<ReviewDto>.Ok(review.ToDto());
    }

    public async Task<GenericResponse<AdRatingDto>> GetAdRatingAsync(int adId)
    {
        if (!await _adRepository.AdExistsAsync(adId))
            return GenericResponse<AdRatingDto>.Fail("Нет объявления с таким идентификатором.", 404);

        var (averageRating, reviewsCount) = await _repository.GetAdRatingAsync(adId);

        AdRatingDto adRatingDto = new()
        {
            AdId = adId,
            AverageRating = Math.Round(averageRating, 1),
            ReviewsCount = reviewsCount
        };

        return GenericResponse<AdRatingDto>.Ok(adRatingDto);
    }
}
