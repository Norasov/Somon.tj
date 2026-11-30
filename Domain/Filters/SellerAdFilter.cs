using Domain.Enums;

namespace Domain.Filters;

public class SellerAdFilter
{
    public string? Phone {get;set;}
    public AdStatus? Status {get;set;}

    public int Page {get;set;} = 1;
    public int PageSize {get;set;} = 10;
}
