using Application.DTOs.CategoryDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappings;
using Application.Responses;
using Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class CategoryService(
    ICategoryRepository repository,
    IMemoryCache cache) : ICategoryService
{   
    public const string AllCategoriesKey = "categories:all";
    private readonly ICategoryRepository _repository = repository;
    private readonly IMemoryCache _cache = cache;

    public async Task<GenericResponse<bool>> AddCategoryAsync(CreateCategoryDto createCategoryDto)
    {
        if (createCategoryDto.ParentCategoryId is not null
            && !await _repository.CategoryExistsAsync(createCategoryDto.ParentCategoryId.Value))
            return GenericResponse<bool>.Fail("Родительская категория не найдена.", 404);

        Category category = new()
        {
            Name = createCategoryDto.Name.Trim(),
            ParentCategoryId = createCategoryDto.ParentCategoryId
        };

        var add = await _repository.AddCategoryAsync(category);
        if (!add)
            return GenericResponse<bool>.Fail("Не удалось добавить.");

        return GenericResponse<bool>.Ok(add, "Created", 201);
    }

    public async Task<GenericResponse<bool>> DeleteCategoryAsync(int id)
    {
        var category = await _repository.GetCategoryAsync(id);
        if (category is null)
            return GenericResponse<bool>.Fail("Нет категории с таким идентификатором.", 404);

        if (await _repository.CategoryHasChildrenAsync(id))
            return GenericResponse<bool>.Fail("Нельзя удалить категорию, у которой есть подкатегории.", 409);

        if (await _repository.CategoryHasAdsAsync(id))
            return GenericResponse<bool>.Fail("Нельзя удалить категорию, в которой есть объявления.", 409);

        var deleted = await _repository.DeleteCategoryAsync(category);
        if (!deleted)
            return GenericResponse<bool>.Fail("Не удалось удалить.");

        return GenericResponse<bool>.Ok(deleted);
    }

    public async Task<GenericResponse<List<CategoryDto>>> GetCategoriesAsync()
    {
        if(_cache.TryGetValue(AllCategoriesKey, out List<CategoryDto>? cached))
            return GenericResponse<List<CategoryDto>>.Ok(cached!);

        var categories = await _repository.GetCategoriesAsync();
        var dtos = categories.Select(c => c.ToDto()).ToList();

        _cache.Set(AllCategoriesKey, dtos, TimeSpan.FromMinutes(10));

        return GenericResponse<List<CategoryDto>>.Ok(dtos);
    }

    public async Task<GenericResponse<CategoryDto>> GetCategoryAsync(int id)
    {
        var category = await _repository.GetCategoryAsync(id);
        if (category is null)
            return GenericResponse<CategoryDto>.Fail("Нет категории с таким идентификатором.", 404);

        return GenericResponse<CategoryDto>.Ok(category.ToDto());
    }

    public async Task<GenericResponse<bool>> UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto, int id)
    {
        var update = await _repository.GetCategoryAsync(id);
        if (update is null)
            return GenericResponse<bool>.Fail("Нет категории с таким идентификатором.", 404);

        if (updateCategoryDto.ParentCategoryId == id)
            return GenericResponse<bool>.Fail("Категория не может быть родителем самой себя.");

        if (updateCategoryDto.ParentCategoryId is not null
            && !await _repository.CategoryExistsAsync(updateCategoryDto.ParentCategoryId.Value))
            return GenericResponse<bool>.Fail("Родительская категория не найдена.", 404);

        update.Name = updateCategoryDto.Name.Trim();
        update.ParentCategoryId = updateCategoryDto.ParentCategoryId;

        var updated = await _repository.UpdateCategoryAsync(update);
        if (!updated)
            return GenericResponse<bool>.Fail("Не удалось обновить.");

        return GenericResponse<bool>.Ok(updated);
    }
}
