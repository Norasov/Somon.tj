using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.AuthDtos;

public class LoginDto
{
    [EmailAddress, Required] public string Email {get;set;}=null!;
    [Required] public string Password {get;set;}=null!;
}
