using System.ComponentModel.DataAnnotations;

namespace GestionUsuarios.Application.DTOs.Auth
{
    public class ResetPasswordRequest
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; }

        [Required]
        [Compare("NewPassword", ErrorMessage = "Las contraseñas no coinciden")]
        public string ConfirmPassword { get; set; }
    }
}