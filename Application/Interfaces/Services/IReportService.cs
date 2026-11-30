using Application.DTOs.ReportDtos;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces.Services;

public interface IReportService
{
    Task<GenericResponse<bool>> AddReportAsync(CreateReportDto createReportDto);
    Task<GenericResponse<bool>> PatchReportAsync(ChangeReportStatusDto changeReportStatusDto, int id);
    Task<PagedResponse<List<ReportDto>>> GetReportsAsync(ReportFilter filter);
    Task<GenericResponse<ReportDto>> GetReportAsync(int id);
    Task<GenericResponse<bool>> DeleteReportAsync(int id);
}
