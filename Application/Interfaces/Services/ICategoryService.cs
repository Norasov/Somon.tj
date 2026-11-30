using Application.DTOs.CategoryDtos;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface ICategoryService
{
    Task<GenericResponse<bool>> AddCategoryAsync(CreateCategoryDto createCategoryDto);
    Task<GenericResponse<bool>> UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto, int id);
    Task<GenericResponse<bool>> DeleteCategoryAsync(int id);
    Task<GenericResponse<List<CategoryDto>>> GetCategoriesAsync();
    Task<GenericResponse<CategoryDto>> GetCategoryAsync(int id);
}
