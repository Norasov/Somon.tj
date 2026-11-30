using Application.Interfaces.Repositories;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ReviewRepository(AppDbContext context) : IReviewRepository
{
    private readonly AppDbContext _context = context;

    public async Task<bool> AddReviewAsync(Review review)
    {
        _context.Reviews.Add(review);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteReviewAsync(Review review)
    {
        _context.Reviews.Remove(review);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Review?> GetReviewAsync(int id)
    {
        return await _context.Reviews.FindAsync(id);
    }

    public async Task<PagedResult<Review>> GetReviewsAsync(int adId, ReviewFilter filter)
    {
        var query = _context.Reviews.AsNoTracking().Where(r => r.AdId == adId);

        if (filter.MinRating is not null)
            query = query.Where(r => r.Rating >= filter.MinRating);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Review>
        {
            Data = items,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<(double AverageRating, int ReviewsCount)> GetAdRatingAsync(int adId)
    {
        var query = _context.Reviews.AsNoTracking().Where(r => r.AdId == adId);

        var reviewsCount = await query.CountAsync();
        if (reviewsCount == 0)
            return (0, 0);

        var averageRating = await query.AverageAsync(r => r.Rating);
        return (averageRating, reviewsCount);
    }
}
