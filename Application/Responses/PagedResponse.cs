namespace Application.Responses;

public class PagedResponse<T> : GenericResponse<T>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }

    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalRecords / (double)PageSize);

    public static PagedResponse<T> Create(T data, int pageNumber, int pageSize, int totalRecords,
        string message = "Retrieved successfully") =>
        new()
        {
            Success = true,
            Code = 200,
            Data = data,
            Message = message,
            Page = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords
        };

    public new static PagedResponse<T> Fail(string message, int code = 400, List<string>? errors = null) =>
        new() { Success = false, Code = code, Message = message, Errors = errors ?? [message] };
}
