using System.ComponentModel.DataAnnotations;

namespace GestionUsuarios.Application.DTOs.Auth
{
    public class TokenValidationRequest
    {
        [Required]
        public string Token { get; set; }
    }
}