using Application.Interfaces.Repositories;
using Application.Responses;
using Domain.Enums;
using Domain.Filters;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AdRepository(AppDbContext context) : IAdRepository
{
    private readonly AppDbContext _context = context;

    public async Task<bool> AddAdAsync(Ad ad)
    {
        _context.Ads.Add(ad);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> AdExistsAsync(int id)
    {
        return await _context.Ads.AnyAsync(a => a.Id == id);
    }

    public async Task<bool> DeleteAdAsync(Ad ad)
    {
        _context.Ads.Remove(ad);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Ad?> GetAdAsync(int id)
    {
        return await _context.Ads.FindAsync(id);
    }

    public async Task<Ad?> GetAdDetailsAsync(int id)
    {
        return await _context.Ads
            .AsNoTracking()
            .Include(a => a.Category)
            .Include(a => a.City)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<PagedResult<Ad>> GetAdsAsync(AdFilter filter)
    {
        var query = _context.Ads.AsNoTracking();

        var status = filter.Status ?? AdStatus.Active;
        query = query.Where(a => a.Status == status);

        if (!string.IsNullOrWhiteSpace(filter.Title))
            query = query.Where(a => a.Title.ToLower().Contains(filter.Title.ToLower()));

        if (filter.CategoryId is not null)
            query = query.Where(a => a.CategoryId == filter.CategoryId);

        if (filter.CityId is not null)
            query = query.Where(a => a.CityId == filter.CityId);

        if (filter.MinPrice is not null)
            query = query.Where(a => a.Price >= filter.MinPrice);

        if (filter.MaxPrice is not null)
            query = query.Where(a => a.Price <= filter.MaxPrice);

        var totalCount = await query.CountAsync();

        var items = await query
            .Include(a => a.Category)
            .Include(a => a.City)
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Ad>
        {
            Data = items,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<bool> IncrementAdViewsAsync(int id)
    {
        return await _context.Ads
            .Where(a => a.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.ViewsCount, a => a.ViewsCount + 1)) > 0;
    }

    public async Task<bool> PatchAdAsync(Ad ad)
    {
        _context.Entry(ad).Property(a => a.Status).IsModified = true;
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAdAsync(Ad ad)
    {
        _context.Ads.Update(ad);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<PagedResult<Ad>> GetAdsBySellerAsync(SellerAdFilter filter)
    {
        var query = _context.Ads.AsNoTracking().Where(a => a.SellerPhone == filter.Phone);

        if (filter.Status is not null)
            query = query.Where(a => a.Status == filter.Status);

        var totalCount = await query.CountAsync();

        var items = await query
            .Include(a => a.Category)
            .Include(a => a.City)
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Ad>
        {
            Data = items,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<List<Ad>> GetPopularAdsAsync(int count)
    {
        return await _context.Ads
            .AsNoTracking()
            .Where(a => a.Status == AdStatus.Active)
            .Include(a => a.Category)
            .Include(a => a.City)
            .OrderByDescending(a => a.ViewsCount)
            .ThenByDescending(a => a.Id)
            .Take(count)
            .ToListAsync();
    }

    public async Task<int> ArchiveAdsCreatedBeforeAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        return await _context.Ads
            .Where(a => a.Status == AdStatus.Active && a.CreatedAt < date)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.Status, AdStatus.Archived), cancellationToken);
    }
}