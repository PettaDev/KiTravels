using System.Security.Claims;
using KiTravelsApi.Data;
using KiTravelsApi.DTOs;
using KiTravelsApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KiTravelsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : BaseController
{
    private readonly KiTravelsDbContext _context;
    public UsuariosController(KiTravelsDbContext context)
    {
        _context = context;
    }

    [HttpGet("eu")]
    public async Task<IActionResult> GetUserData()
    {
        Usuario? usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == GetIdByToken());
        if (usuario == null)
            return BadRequest("Usuario nao encontrado");

        return Ok(new { id = usuario.Id, email = usuario.Email, name = usuario.Nome });
    }
}