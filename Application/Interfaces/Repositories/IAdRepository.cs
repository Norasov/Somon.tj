using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Interfaces.Repositories;

public interface IAdRepository
{
    Task<bool> AddAdAsync(Ad ad);
    Task<bool> UpdateAdAsync(Ad ad);
    Task<bool> PatchAdAsync(Ad ad);
    Task<bool> DeleteAdAsync(Ad ad);
    Task<PagedResult<Ad>> GetAdsAsync(AdFilter filter);
    Task<Ad?> GetAdAsync(int id);
    Task<Ad?> GetAdDetailsAsync(int id);
    Task<bool> AdExistsAsync(int id);
    Task<bool> IncrementAdViewsAsync(int id);
    Task<PagedResult<Ad>> GetAdsBySellerAsync(SellerAdFilter filter);
    Task<List<Ad>> GetPopularAdsAsync(int count);
    Task<int> ArchiveAdsCreatedBeforeAsync(DateTime date, CancellationToken cancellationToken = default);
}
