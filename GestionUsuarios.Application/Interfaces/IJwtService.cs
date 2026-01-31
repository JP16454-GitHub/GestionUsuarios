using GestionUsuarios.Application.DTOs.Auth;
using GestionUsuarios.Domain.Entities;
using System.Security.Claims;

namespace GestionUsuarios.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(Usuario usuario);
        ClaimsPrincipal ValidateToken(string token);
        TokenValidationResponse ValidateTokenWithDetails(string token);
        string GenerateRefreshToken();
    }
}