using KiTravelsApi.Data;
using KiTravelsApi.DTOs;
using KiTravelsApi.Models;
using KiTravelsApi.Services;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KiTravelsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly KiTravelsDbContext _context;
    private readonly AuthService _auth;
    public AuthController(KiTravelsDbContext context, AuthService auth)
    {
        _context = context;
        _auth = auth;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(DTOs.LoginRequest loginUsuario)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        Usuario? usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == loginUsuario.Email);

        if (usuario == null || !_auth.VerifyPasswordHash(loginUsuario.Senha, usuario.SenhaHash!, usuario.SenhaSalt!))
            return Unauthorized("Email ou senha incorreto");

        string token = _auth.GenerateToken(usuario);

        Response.Cookies.Append("jwt-token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddMonths(1)
        });

        await _context.SaveChangesAsync();

        return Ok(new { Message = "Logado com sucesso", Usuario = new { usuario.Email, usuario.Nome } });
    }

    [HttpPost("registrar")]
    public async Task<IActionResult> Register(DTOs.RegisterRequest registerUsuario)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (await _context.Usuarios.AnyAsync(u => u.Email == registerUsuario.Email))
        {
            return BadRequest("Email em uso");
        }

        Usuario usuario = new Usuario
        {
            Email = registerUsuario.Email,
            Nome = registerUsuario.Nome
        };

        _auth.CreatePasswordHash(registerUsuario.Senha, out byte[] hash, out byte[] salt);
        usuario.SenhaHash = hash;
        usuario.SenhaSalt = salt;

        await _context.Usuarios.AddAsync(usuario);
        await _context.SaveChangesAsync();

        return Ok("Usuario '" + usuario.Nome + "' registrado com sucesso!");
    }
}