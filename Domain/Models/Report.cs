using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Models;

public class Report
{
    public int Id {get;set;}
    public ReportReason Reason {get;set;}

    [MaxLength(1000)]
    public string? Description {get;set;}

    public ReportStatus Status {get;set;} = ReportStatus.Pending;
    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;

    public int AdId {get;set;}
    public Ad Ad {get;set;}=null!;
}
