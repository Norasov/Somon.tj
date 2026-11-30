using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Domain.Models;

public class Ad
{
    public int Id {get;set;}

    [Required, MaxLength(150)]
    public string Title {get;set;}=null!;

    [MaxLength(2000)]
    public string? Description {get;set;}

    [Range(0, 1_000_000_000)]
    public decimal Price {get;set;}

    public AdStatus Status {get;set;} = AdStatus.Active;
    public int ViewsCount {get;set;}
    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;

    [Required, MaxLength(100)]
    public string SellerName {get;set;}=null!;

    [Required, Phone, MaxLength(20)]
    public string SellerPhone {get;set;}=null!;

    public int CategoryId {get;set;}
    public Category Category {get;set;}=null!;

    public int CityId {get;set;}
    public City City {get;set;}=null!;

    public List<Review> Reviews {get;set;} = [];
    public List<Report> Reports {get;set;} = [];
}
