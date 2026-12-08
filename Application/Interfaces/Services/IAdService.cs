using Application.DTOs.AdDtos;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces.Services;

public interface IAdService
{
    Task<GenericResponse<bool>> AddAdAsync(CreateAdDto createAdDto);
    Task<GenericResponse<bool>> UpdateAdAsync(UpdateAdDto updateAdDto, int id);
    Task<GenericResponse<bool>> PatchAdAsync(ChangeAdStatusDto changeAdStatusDto, int id);
    Task<GenericResponse<bool>> DeleteAdAsync(int id);
    Task<PagedResponse<List<AdDto>>> GetAdsAsync(AdFilter filter);
    Task<GenericResponse<AdDetailsDto>> GetAdAsync(int id);
    Task<PagedResponse<List<AdDto>>> GetAdsBySellerAsync(SellerAdFilter filter);
    Task<GenericResponse<List<AdDto>>> GetPopularAdsAsync(int count);
    Task<int> ArchiveExpiredAdsAsync(CancellationToken cancellationToken = default);
}
