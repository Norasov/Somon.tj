using Application.DTOs.ReportDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappings;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Services;

public class ReportService(
    IReportRepository repository,
    IAdRepository adRepository) : IReportService
{
    private readonly IReportRepository _repository = repository;
    private readonly IAdRepository _adRepository = adRepository;

    public async Task<GenericResponse<bool>> AddReportAsync(CreateReportDto createReportDto)
    {
        if (!await _adRepository.AdExistsAsync(createReportDto.AdId))
            return GenericResponse<bool>.Fail("Нет объявления с таким идентификатором.", 404);

        Report report = new()
        {
            Reason = createReportDto.Reason,
            Description = createReportDto.Description?.Trim(),
            AdId = createReportDto.AdId
        };

        var add = await _repository.AddReportAsync(report);
        if (!add)
            return GenericResponse<bool>.Fail("Не удалось добавить.");

        return GenericResponse<bool>.Ok(add, "Created", 201);
    }

    public async Task<PagedResponse<List<ReportDto>>> GetReportsAsync(ReportFilter filter)
    {
        if (filter.Page < 1) filter.Page = 1;
        if (filter.PageSize < 1) filter.PageSize = 10;
        if (filter.PageSize > 50) filter.PageSize = 50;

        var result = await _repository.GetReportsAsync(filter);

        return PagedResponse<List<ReportDto>>.Create(
            result.Data.Select(r => r.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<GenericResponse<bool>> PatchReportAsync(ChangeReportStatusDto changeReportStatusDto, int id)
    {
        var patch = await _repository.GetReportAsync(id);
        if (patch is null)
            return GenericResponse<bool>.Fail("Нет жалобы с таким идентификатором.", 404);

        patch.Status = changeReportStatusDto.Status;

        var updated = await _repository.PatchReportAsync(patch);
        if (!updated)
            return GenericResponse<bool>.Fail("Не удалось обновить.");

        return GenericResponse<bool>.Ok(updated);
    }

    public async Task<GenericResponse<ReportDto>> GetReportAsync(int id)
    {
        var report = await _repository.GetReportDetailsAsync(id);
        if (report is null)
            return GenericResponse<ReportDto>.Fail("Нет жалобы с таким идентификатором.", 404);

        return GenericResponse<ReportDto>.Ok(report.ToDto());
    }

    public async Task<GenericResponse<bool>> DeleteReportAsync(int id)
    {
        var report = await _repository.GetReportAsync(id);
        if (report is null)
            return GenericResponse<bool>.Fail("Нет жалобы с таким идентификатором.", 404);

        var deleted = await _repository.DeleteReportAsync(report);
        if (!deleted)
            return GenericResponse<bool>.Fail("Не удалось удалить.");

        return GenericResponse<bool>.Ok(deleted);
    }
}
