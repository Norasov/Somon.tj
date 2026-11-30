using Application.DTOs.ReportDtos;
using Domain.Models;

namespace Application.Mappings;

public static class ReportMappings
{
    public static ReportDto ToDto(this Report r) => new()
    {
        Id = r.Id,
        Reason = r.Reason,
        Description = r.Description,
        Status = r.Status,
        CreatedAt = r.CreatedAt,
        AdId = r.AdId,
        AdTitle = r.Ad.Title
    };
}
