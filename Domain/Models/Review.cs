using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Review
{
    public int Id {get;set;}

    [Range(1, 5)]
    public int Rating {get;set;}

    [MaxLength(500)]
    public string? Comment {get;set;}

    [Required, MaxLength(100)]
    public string AuthorName {get;set;}=null!;

    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;

    public int AdId {get;set;}
    public Ad Ad {get;set;}=null!;
}
