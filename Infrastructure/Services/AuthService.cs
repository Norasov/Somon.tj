using System.Net;
using Application.DTOs.AuthDtos;
using Application.DTOs.EmailDtos;
using Application.Interfaces.Services;
using Application.Responses;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services;

public class AuthService(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    IEmailQueue emailQueue) : IAuthService
{
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly SignInManager<AppUser> _signInManager = signInManager;
    private readonly IEmailQueue _emailQueue = emailQueue;
    public async Task<GenericResponse<bool>> LoginAsync(LoginDto loginDto)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);
        if(user is null)
            return GenericResponse<bool>.Fail("Неверный email или пароль.", 401);

        var result = await _signInManager.PasswordSignInAsync(user, loginDto.Password, isPersistent:false, lockoutOnFailure:true);

        if(result.IsLockedOut)
            return GenericResponse<bool>.Fail("Аккаунт временно заблокирован.", 423);
        
        if(result.Succeeded)
             return GenericResponse<bool>.Ok(true, "Вход выполнен.");
        
        return GenericResponse<bool>.Fail("Неверный email или пароль.", 401);
    }

    public async Task<GenericResponse<bool>> LogOutAsync()
    {
        await _signInManager.SignOutAsync();
        return GenericResponse<bool>.Ok(true, "Вы вышли из аккаунта.");
    }

    public async Task<GenericResponse<bool>> RegisterAsync(RegisterDto registerDto)
    {
        AppUser appUser = new()
        {
            FullName = registerDto.FullName,
            UserName = registerDto.UserName,
            Email = registerDto.Email
        };

        var create = await _userManager.CreateAsync(appUser, registerDto.Password);

        if(!create.Succeeded)
            return GenericResponse<bool>.Fail(
                "Не удалось зарегистрировать пользователя.", 
                400, 
                create.Errors.Select(e => e.Description).ToList());

        var fullName = WebUtility.HtmlEncode(registerDto.FullName);

        await _emailQueue.EnqueueAsync(new EmailMessageDto
        {
            To = registerDto.Email,
            Subject = "Друг в беде",
            Body = $"Здравствуйте, {fullName}! Вашему другу срочно нужно 50 сомони отправьте ему эи деньги пожалуйста"
        });
        
        return GenericResponse<bool>.Ok(true, "Created", 201);
    }
}