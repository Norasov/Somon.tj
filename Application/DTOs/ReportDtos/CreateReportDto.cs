using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.ReportDtos;

public class CreateReportDto
{
    public ReportReason Reason { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Range(1, int.MaxValue)] public int AdId { get; set; }
}
