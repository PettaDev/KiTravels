using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KiTravelsApi.Controllers;

[Authorize]
[ApiController]
public class BaseController : ControllerBase
{
    protected Guid GetIdByToken()
    {
        var userIdClaim = User?.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
            throw new UnauthorizedAccessException("Usuario nao encontrado");

        return Guid.Parse(userIdClaim.Value);
    }
}