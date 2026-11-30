using Application.Interfaces.Repositories;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ReportRepository(AppDbContext context) : IReportRepository
{
    private readonly AppDbContext _context = context;

    public async Task<bool> AddReportAsync(Report report)
    {
        _context.Reports.Add(report);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Report?> GetReportAsync(int id)
    {
        return await _context.Reports.FindAsync(id);
    }

    public async Task<PagedResult<Report>> GetReportsAsync(ReportFilter filter)
    {
        var query = _context.Reports.AsNoTracking();

        if (filter.Status is not null)
            query = query.Where(r => r.Status == filter.Status);

        if (filter.Reason is not null)
            query = query.Where(r => r.Reason == filter.Reason);

        if (filter.AdId is not null)
            query = query.Where(r => r.AdId == filter.AdId);

        var totalCount = await query.CountAsync();

        var items = await query
            .Include(r => r.Ad)
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Report>
        {
            Data = items,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<bool> PatchReportAsync(Report report)
    {
        _context.Entry(report).Property(r => r.Status).IsModified = true;
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteReportAsync(Report report)
    {
        _context.Reports.Remove(report);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Report?> GetReportDetailsAsync(int id)
    {
        return await _context.Reports
            .AsNoTracking()
            .Include(r => r.Ad)
            .FirstOrDefaultAsync(r => r.Id == id);
    }
}
