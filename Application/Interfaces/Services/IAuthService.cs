using Application.DTOs.AuthDtos;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IAuthService
{
    Task<GenericResponse<bool>> RegisterAsync(RegisterDto registerDto);
    Task<GenericResponse<bool>> LoginAsync(LoginDto loginDto);
    Task<GenericResponse<bool>> LogOutAsync();
}
