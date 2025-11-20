using Microsoft.AspNetCore.Mvc;
using StarTechTask.Application.Dtos;
using StarTechTask.Application.Interfaces;

namespace StarTechTask.Api.Controllers;

[ApiController]
[Route("connect")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("token")]
    public async Task<IActionResult> Token([FromBody] TokenRequest req)
    {
        var token = await _auth.GetTokenAsync(req);
        if (token == null) return Unauthorized();
        return Ok(token);
    }
}
