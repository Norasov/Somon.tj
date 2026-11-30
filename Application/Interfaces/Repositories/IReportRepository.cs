using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces.Repositories;

public interface IReportRepository
{
    Task<bool> AddReportAsync(Report report);
    Task<bool> PatchReportAsync(Report report);
    Task<PagedResult<Report>> GetReportsAsync(ReportFilter filter);
    Task<Report?> GetReportAsync(int id);
    Task<bool> DeleteReportAsync(Report report);
    Task<Report?> GetReportDetailsAsync(int id);
}
