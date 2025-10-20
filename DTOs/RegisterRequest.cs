using System.ComponentModel.DataAnnotations;

namespace KiTravelsApi.DTOs;

public class RegisterRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string Nome { get; set; } = null!;

    [Required, MinLength(6)]
    public string Senha { get; set; } = null!;
}