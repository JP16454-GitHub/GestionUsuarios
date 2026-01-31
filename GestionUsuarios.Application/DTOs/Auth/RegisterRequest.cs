using System.ComponentModel.DataAnnotations;

namespace GestionUsuarios.Application.DTOs.Auth
{
    public class RegisterRequest
    {
        [Required]
        [MaxLength(250)]
        public string UserName { get; set; }

        [Required]
        [MaxLength(250)]
        [MinLength(6)]
        public string Password { get; set; }

        [Required]
        [MaxLength(250)]
        public string Nombre { get; set; }

        [Required]
        public int IdRolName { get; set; }
    }
}