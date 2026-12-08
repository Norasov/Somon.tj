using Application.DTOs.AdDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Mappings;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Services;

public class AdService(
    IAdRepository repository,
    ICategoryRepository categoryRepository,
    ICityRepository cityRepository) : IAdService
{
    private readonly IAdRepository _repository = repository;
    private readonly ICategoryRepository _categoryRepository = categoryRepository;
    private readonly ICityRepository _cityRepository = cityRepository;

    public async Task<GenericResponse<bool>> AddAdAsync(CreateAdDto createAdDto)
    {
        if (!await _categoryRepository.CategoryExistsAsync(createAdDto.CategoryId))
            return GenericResponse<bool>.Fail("Нет категории с таким идентификатором.", 404);

        if (!await _cityRepository.CityExistsAsync(createAdDto.CityId))
            return GenericResponse<bool>.Fail("Нет города с таким идентификатором.", 404);

        Ad ad = new()
        {
            Title = createAdDto.Title.Trim(),
            Description = createAdDto.Description?.Trim(),
            Price = createAdDto.Price,
            SellerName = createAdDto.SellerName.Trim(),
            SellerPhone = createAdDto.SellerPhone.Trim(),
            CategoryId = createAdDto.CategoryId,
            CityId = createAdDto.CityId
        };

        var add = await _repository.AddAdAsync(ad);
        if (!add)
            return GenericResponse<bool>.Fail("Не удалось добавить.");

        return GenericResponse<bool>.Ok(add, "Created", 201);
    }

    public async Task<GenericResponse<bool>> DeleteAdAsync(int id)
    {
        var ad = await _repository.GetAdAsync(id);
        if (ad is null)
            return GenericResponse<bool>.Fail("Нет объявления с таким идентификатором.", 404);

        var deleted = await _repository.DeleteAdAsync(ad);
        if (!deleted)
            return GenericResponse<bool>.Fail("Не удалось удалить.");

        return GenericResponse<bool>.Ok(deleted);
    }

    public async Task<GenericResponse<AdDetailsDto>> GetAdAsync(int id)
    {
        var ad = await _repository.GetAdDetailsAsync(id);
        if (ad is null)
            return GenericResponse<AdDetailsDto>.Fail("Нет объявления с таким идентификатором.", 404);

        await _repository.IncrementAdViewsAsync(id);
        ad.ViewsCount++;

        return GenericResponse<AdDetailsDto>.Ok(ad.ToDetailsDto());
    }

    public async Task<PagedResponse<List<AdDto>>> GetAdsAsync(AdFilter filter)
    {
        if (filter.Page < 1) filter.Page = 1;
        if (filter.PageSize < 1) filter.PageSize = 10;
        if (filter.PageSize > 50) filter.PageSize = 50;
        filter.Title = string.IsNullOrWhiteSpace(filter.Title) ? null : filter.Title.Trim();

        if (filter.MinPrice > filter.MaxPrice)
            return PagedResponse<List<AdDto>>.Fail("Минимальная цена не может быть больше максимальной.");

        var result = await _repository.GetAdsAsync(filter);

        return PagedResponse<List<AdDto>>.Create(
            result.Data.Select(a => a.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<GenericResponse<bool>> PatchAdAsync(ChangeAdStatusDto changeAdStatusDto, int id)
    {
        var patch = await _repository.GetAdAsync(id);
        if (patch is null)
            return GenericResponse<bool>.Fail("Нет объявления с таким идентификатором.", 404);

        patch.Status = changeAdStatusDto.Status;

        var updated = await _repository.PatchAdAsync(patch);
        if (!updated)
            return GenericResponse<bool>.Fail("Не удалось обновить.");

        return GenericResponse<bool>.Ok(updated);
    }

    public async Task<GenericResponse<bool>> UpdateAdAsync(UpdateAdDto updateAdDto, int id)
    {
        var update = await _repository.GetAdAsync(id);
        if (update is null)
            return GenericResponse<bool>.Fail("Нет объявления с таким идентификатором.", 404);

        if (!await _categoryRepository.CategoryExistsAsync(updateAdDto.CategoryId))
            return GenericResponse<bool>.Fail("Нет категории с таким идентификатором.", 404);

        if (!await _cityRepository.CityExistsAsync(updateAdDto.CityId))
            return GenericResponse<bool>.Fail("Нет города с таким идентификатором.", 404);

        update.Title = updateAdDto.Title.Trim();
        update.Description = updateAdDto.Description?.Trim();
        update.Price = updateAdDto.Price;
        update.SellerName = updateAdDto.SellerName.Trim();
        update.SellerPhone = updateAdDto.SellerPhone.Trim();
        update.CategoryId = updateAdDto.CategoryId;
        update.CityId = updateAdDto.CityId;

        var updated = await _repository.UpdateAdAsync(update);
        if (!updated)
            return GenericResponse<bool>.Fail("Не удалось обновить.");

        return GenericResponse<bool>.Ok(updated);
    }

    public async Task<PagedResponse<List<AdDto>>> GetAdsBySellerAsync(SellerAdFilter filter)
    {
        if (string.IsNullOrWhiteSpace(filter.Phone))
            return PagedResponse<List<AdDto>>.Fail("Необходимо указать номер телефона продавца.");

        if (filter.Page < 1) filter.Page = 1;
        if (filter.PageSize < 1) filter.PageSize = 10;
        if (filter.PageSize > 50) filter.PageSize = 50;
        filter.Phone = filter.Phone.Trim();

        var result = await _repository.GetAdsBySellerAsync(filter);

        return PagedResponse<List<AdDto>>.Create(
            result.Data.Select(a => a.ToDto()).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }

    public async Task<GenericResponse<List<AdDto>>> GetPopularAdsAsync(int count)
    {
        if (count < 1) count = 10;
        if (count > 50) count = 50;

        var ads = await _repository.GetPopularAdsAsync(count);

        return GenericResponse<List<AdDto>>.Ok(ads.Select(a => a.ToDto()).ToList());
    }

    public async Task<int> ArchiveExpiredAdsAsync(CancellationToken cancellationToken = default)
    {
        var expirationDate = DateTime.UtcNow.AddDays(-30);
        return await _repository.ArchiveAdsCreatedBeforeAsync(expirationDate, cancellationToken);
    }

}
