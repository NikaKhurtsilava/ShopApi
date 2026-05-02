using Microsoft.AspNetCore.Mvc;
using ShopApi.Application.Services;
using ShopApi.Presentation.Contracts.Requests;

namespace ShopApi.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public ActionResult<string> Login([FromBody] LoginRequest  request)
    {
        var token = _authService.GenerateToken(request.Username);

        return Ok(token);
    }
}
