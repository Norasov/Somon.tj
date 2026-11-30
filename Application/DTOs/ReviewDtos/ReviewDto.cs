namespace Application.DTOs.ReviewDtos;

public class ReviewDto
{
    public int Id {get;set;}
    public int Rating {get;set;}
    public string? Comment {get;set;}
    public string AuthorName {get;set;}=null!;
    public DateTime CreatedAt {get;set;}
    public int AdId {get;set;}
}
