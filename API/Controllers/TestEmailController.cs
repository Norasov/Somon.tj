using API.Extensions;
using Application.Interfaces.Services;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestEmailController(IEmailSender emailSender, IWebHostEnvironment env) : ControllerBase
{
    private readonly IEmailSender _emailSender = emailSender;
    private readonly IWebHostEnvironment _env = env;

    [HttpPost]
    public async Task<IActionResult> Send(string to)
    {
        if(!_env.IsDevelopment())
            return NotFound();
            
        await _emailSender.SendEmailAsync(
            to,
            "Test Somon.tj",
            "Privet! Eto testovoe pismo is Somon.tj"
        );

        return this.ToActionResult(GenericResponse<bool>.Ok(true, "Письмо отправлено."));
    }
}
