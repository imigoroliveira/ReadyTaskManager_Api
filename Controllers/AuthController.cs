using ready_taskmanager_API.Models.Requests;
using Microsoft.AspNetCore.Mvc;
using ready_taskmanager_API.Services.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var authResult = await _authService.LoginAsync(request);

        if (authResult == null)
            return Unauthorized(new { error = "Credenciais inválidas" });

        return Ok(new
        {
            token = authResult.Token,
            user = authResult.Usuario
        });
    }
}