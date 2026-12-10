using API.Extensions;
using Application.DTOs.CategoryDtos;
using Application.Interfaces.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class CategoriesController(ICategoryService service) : ControllerBase
{
    private readonly ICategoryService _service = service;

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _service.GetCategoriesAsync();
        return this.ToActionResult(categories);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCategory(int id)
    {
        var category = await _service.GetCategoryAsync(id);
        return this.ToActionResult(category);
    }

    [HttpPost]
    public async Task<IActionResult> AddCategory(CreateCategoryDto createCategoryDto)
    {
        var add = await _service.AddCategoryAsync(createCategoryDto);
        return this.ToActionResult(add);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto, int id)
    {
        var update = await _service.UpdateCategoryAsync(updateCategoryDto, id);
        return this.ToActionResult(update);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var delete = await _service.DeleteCategoryAsync(id);
        return this.ToActionResult(delete);
    }
}
