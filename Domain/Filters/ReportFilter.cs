using Domain.Enums;

namespace Domain.Filters;

public class ReportFilter
{
    public ReportStatus? Status {get;set;}
    public ReportReason? Reason {get;set;}
    public int? AdId {get;set;}

    public int Page {get;set;} = 1;
    public int PageSize {get;set;} = 10;
}
