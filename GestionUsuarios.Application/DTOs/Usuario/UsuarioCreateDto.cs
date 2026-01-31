using System.ComponentModel.DataAnnotations;

namespace GestionUsuarios.Application.DTOs.Usuario
{
    public class UsuarioCreateDto
    {
        [Required]
        [MaxLength(250)]
        public string Usuario { get; set; }

        [Required]
        [MaxLength(250)]
        public string Password { get; set; }

        [Required]
        [MaxLength(250)]
        public string Nombre { get; set; }

        [Required]
        public int IdRolUsuario { get; set; }

        [Required]
        public int Estatus { get; set; } = 1;
    }
}