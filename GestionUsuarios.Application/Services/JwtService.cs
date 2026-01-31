using GestionUsuarios.Application.DTOs.Auth;
using GestionUsuarios.Application.Interfaces;
using GestionUsuarios.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GestionUsuarios.Application.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(Usuario usuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.IdUsuario.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, usuario.UsuarioName),
                new Claim(JwtRegisteredClaimNames.GivenName, usuario.Nombre),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.UsuarioName),
                new Claim(ClaimTypes.GivenName, usuario.Nombre),
                new Claim(ClaimTypes.Role, usuario.RolName?.Descripcion ?? ""),
                new Claim("IdRol", usuario.IdRolUsuario.ToString()),
                new Claim("Estatus", usuario.Estatus.ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(Convert.ToDouble(_configuration["Jwt:ExpireHours"])),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"]
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private string CleanToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return string.Empty;

            // Si el token viene con "Bearer ", lo quitamos
            if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return token.Substring(7).Trim();
            }
            return token.Trim();
        }

        public ClaimsPrincipal ValidateToken(string token)
        {
            // 🔥 LIMPIEZA AQUÍ
            token = CleanToken(token);

            if (string.IsNullOrEmpty(token)) return null;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = !string.IsNullOrEmpty(_configuration["Jwt:Issuer"]),
                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidateAudience = !string.IsNullOrEmpty(_configuration["Jwt:Audience"]),
                ValidAudience = _configuration["Jwt:Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            try
            {
                return tokenHandler.ValidateToken(token, validationParameters, out _);
            }
            catch (SecurityTokenException)
            {
                return null;
            }
        }

        public TokenValidationResponse ValidateTokenWithDetails(string token)
        {
            // 🔥 LIMPIEZA AQUÍ TAMBIÉN
            token = CleanToken(token);


            var principal = ValidateToken(token);

            if (principal == null)
            {
                return new TokenValidationResponse
                {
                    IsValid = false,
                    Message = "Token inválido o expirado"
                };
            }

            var jwtToken = new JwtSecurityToken(token);
            var expiration = jwtToken.ValidTo;
            var username = principal.FindFirst(ClaimTypes.Name)?.Value;
            var rol = principal.FindFirst(ClaimTypes.Role)?.Value;

            return new TokenValidationResponse
            {
                IsValid = true,
                Message = "Token válido",
                Expiration = expiration,
                Usuario = username,
                Rol = rol
            };
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
}