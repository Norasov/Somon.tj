namespace Domain.Filters;

public class ReviewFilter
{
    public int? MinRating {get;set;}

    public int Page {get;set;} = 1;
    public int PageSize {get;set;} = 10;
}
