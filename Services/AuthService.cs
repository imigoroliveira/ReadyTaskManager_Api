using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ready_taskmanager_API.Data;
using ready_taskmanager_API.Models;
using ready_taskmanager_API.Models.Requests;
using ready_taskmanager_API.Models.Responses;
using ready_taskmanager_API.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ready_taskmanager_API.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;

    public AuthService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Login) ||
            string.IsNullOrWhiteSpace(request.Senha))
            return null;

        var login = request.Login.Trim().ToLower();

        var user = await _context.Users.FirstOrDefaultAsync(u =>
            u.Email.ToLower() == login ||
            u.Usuario.ToLower() == login
        );

        if (user == null)
            return null;

        if (user.Senha != request.Senha)
            return null;

        var token = GenerateJwtToken(user);

        return new LoginResponse
        {
            Email = user.Email,
            Usuario = user.Usuario,
            Token = token
        };
    }


    private string GenerateJwtToken(UserEntity user)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("CHAVE_JWT_READYTASK_SSJWT_2203459363626")
        );

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.),
        new Claim(ClaimTypes.Email, user.Email)
    };

        var token = new JwtSecurityToken(
            issuer: "ready-api",
            audience: "ready-api",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

}