using Domain.Enums;

namespace Application.DTOs.AdDtos;

public class AdDetailsDto
{
    public int Id {get;set;}
    public string Title {get;set;}=null!;
    public string? Description {get;set;}
    public decimal Price {get;set;}
    public AdStatus Status {get;set;}
    public int ViewsCount {get;set;}
    public DateTime CreatedAt {get;set;}
    public int CategoryId {get;set;}
    public string CategoryName {get;set;}=null!;
    public int CityId {get;set;}
    public string CityName {get;set;}=null!;
    public string SellerName {get;set;}=null!;
    public string SellerPhone {get;set;}=null!;
}
