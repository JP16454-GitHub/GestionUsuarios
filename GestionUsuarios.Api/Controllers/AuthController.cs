using GestionUsuarios.Application.DTOs.Auth;
using GestionUsuarios.Application.Interfaces;
using GestionUsuarios.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GestionUsuarios.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IJwtService _jwtService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IAuthService authService,
            IJwtService jwtService,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _jwtService = jwtService;
            _logger = logger;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var response = await _authService.LoginAsync(request);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning($"Intento de login fallido: {request?.Username}");
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error en login para usuario: {request?.Username}");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPost("register")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                var response = await _authService.RegisterAsync(request);
                _logger.LogInformation($"Usuario registrado: {request.UserName}");
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al registrar usuario: {request.UserName}");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var result = await _authService.ChangePasswordAsync(userId, request);

                if (result)
                {
                    _logger.LogInformation($"Contraseña cambiada para usuario ID: {userId}");
                    return Ok(new { message = "Contraseña cambiada exitosamente" });
                }

                return BadRequest(new { message = "No se pudo cambiar la contraseña" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar contraseña");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPost("reset-password")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            try
            {
                // Validar que las contraseñas coincidan
                if (request.NewPassword != request.ConfirmPassword)
                {
                    return BadRequest(new { message = "Las contraseñas no coinciden" });
                }

                // Validar longitud mínima
                if (request.NewPassword.Length < 6)
                {
                    return BadRequest(new { message = "La contraseña debe tener al menos 6 caracteres" });
                }

                var result = await _authService.ResetPasswordAsync(request.Username, request.NewPassword);

                if (result)
                {
                    _logger.LogInformation($"Contraseña restablecida para usuario: {request.Username}");
                    return Ok(new
                    {
                        success = true,
                        message = "Contraseña restablecida exitosamente"
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = "No se pudo restablecer la contraseña"
                });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Usuario no encontrado para resetear contraseña: {request.Username}");
                return NotFound(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al restablecer contraseña para usuario: {request.Username}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error interno del servidor al restablecer la contraseña"
                });
            }
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var username = User.FindFirst(ClaimTypes.Name)?.Value;
                var nombre = User.FindFirst(ClaimTypes.GivenName)?.Value;
                var rol = User.FindFirst(ClaimTypes.Role)?.Value;
                var idRol = User.FindFirst("IdRol")?.Value;

                return Ok(new
                {
                    IdUsuario = userId,
                    Usuario = username,
                    Nombre = nombre,
                    Rol = rol,
                    IdRol = idRol
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener perfil de usuario");
                return StatusCode(500, new { message = "Error al obtener el perfil" });
            }
        }

        [HttpPost("validate-token")]
        [AllowAnonymous]
        public IActionResult ValidateToken([FromBody] TokenValidationRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Token))
                {
                    return Ok(new { isValid = false, message = "Token no proporcionado" });
                }

                // Aquí podrías agregar lógica para validar el token
                // Por ahora, solo retornamos un ejemplo
                return Ok(new
                {
                    isValid = !string.IsNullOrEmpty(request.Token),
                    message = "Token válido"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al validar token");
                return StatusCode(500, new { message = "Error al validar el token" });
            }
        }

        [HttpPost("validate-token-details")]
        [AllowAnonymous]
        public IActionResult ValidateTokenDetails([FromBody] TokenValidationRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Token))
                {
                    return BadRequest(new { message = "Token no proporcionado" });
                }

                var validationResponse = _jwtService.ValidateTokenWithDetails(request.Token);

                return Ok(validationResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al validar token con detalles");
                return StatusCode(500, new { message = "Error al validar el token" });
            }
        }






    }
}