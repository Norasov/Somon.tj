using Domain.Enums;

namespace Application.DTOs.ReportDtos;

public class ReportDto
{
    public int Id {get;set;}
    public ReportReason Reason {get;set;}
    public string? Description {get;set;}
    public ReportStatus Status {get;set;}
    public DateTime CreatedAt {get;set;}
    public int AdId {get;set;}
    public string AdTitle {get;set;}=null!;
}
