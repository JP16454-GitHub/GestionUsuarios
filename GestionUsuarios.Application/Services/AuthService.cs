using GestionUsuarios.Application.DTOs.Auth;
using GestionUsuarios.Application.Interfaces;
using GestionUsuarios.Domain.Entities;
using GestionUsuarios.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GestionUsuarios.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IJwtService _jwtService;
        private readonly IConfiguration _configuration;

        public AuthService(
            IUsuarioRepository usuarioRepository,
            IJwtService jwtService,
            IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _jwtService = jwtService;
            _configuration = configuration;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var usuario = await _usuarioRepository.GetByUsernameAsync(request.Username);

            if (usuario == null || usuario.Estatus != 1)
                throw new UnauthorizedAccessException("Usuario o contraseña incorrectos");

            var hashedPassword = HashPassword(request.Password);

            if (usuario.Password != hashedPassword)
                throw new UnauthorizedAccessException("Usuario o contraseña incorrectos");

            var token = _jwtService.GenerateToken(usuario);

            return new LoginResponse
            {
                Token = token,
                Nombre = usuario.Nombre,
                Rol = usuario.RolName?.Descripcion,
                IdUsuario = usuario.IdUsuario,
                IdRol = usuario.IdRolUsuario,
                Expiration = DateTime.UtcNow.AddHours(Convert.ToDouble(_configuration["Jwt:ExpireHours"]))
            };
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            var existingUser = await _usuarioRepository.GetByUsernameAsync(request.UserName);
            if (existingUser != null)
                throw new InvalidOperationException("El nombre de usuario ya está en uso");

            var hashedPassword = HashPassword(request.Password);

            var usuario = new Usuario
            {
                UsuarioName = request.UserName,
                Password = hashedPassword,
                Nombre = request.Nombre,
                IdRolUsuario = request.IdRolName,
                Estatus = 1
            };

            await _usuarioRepository.AddAsync(usuario);

            return new RegisterResponse
            {
                Success = true,
                Message = "Usuario registrado exitosamente",
                UsuarioId = usuario.IdUsuario
            };
        }

        public async Task<bool> ChangePasswordAsync(int usuarioId, ChangePasswordRequest request)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(usuarioId);
            if (usuario == null)
                throw new KeyNotFoundException("Usuario no encontrado");

            var currentHashedPassword = HashPassword(request.CurrentPassword);
            if (usuario.Password != currentHashedPassword)
                throw new UnauthorizedAccessException("La contraseña actual es incorrecta");

            var newHashedPassword = HashPassword(request.NewPassword);
            usuario.Password = newHashedPassword;

            await _usuarioRepository.UpdateAsync(usuario);
            return true;
        }

        public async Task<bool> ResetPasswordAsync(string username, string newPassword)
        {
            try
            {
                var usuario = await _usuarioRepository.GetByUsernameAsync(username);

                if (usuario == null)
                    throw new KeyNotFoundException($"Usuario '{username}' no encontrado");

                var hashedPassword = HashPassword(newPassword);
                usuario.Password = hashedPassword;

                await _usuarioRepository.UpdateAsync(usuario);

                // Opcional: Registrar el cambio de contraseña
                Console.WriteLine($"Contraseña restablecida para el usuario: {username}");

                return true;
            }
            catch (Exception ex)
            {
                // Log del error
                Console.WriteLine($"Error al restablecer contraseña: {ex.Message}");
                throw;
            }
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            var hashToVerify = HashPassword(password);
            return hashToVerify == hashedPassword;
        }
    }
}