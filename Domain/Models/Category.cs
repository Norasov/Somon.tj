using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Category
{
    public int Id {get;set;}

    [Required, MaxLength(100)]
    public string Name {get;set;}=null!;

    public int? ParentCategoryId {get;set;}
    public Category? Parent {get;set;}
    public List<Category> Children {get;set;} = [];

    public List<Ad> Ads {get;set;} = [];
}
