using System.ComponentModel.DataAnnotations;

namespace GestionUsuarios.Application.DTOs.Rol
{
    public class RolUpdateDto
    {
        [Required]
        [MaxLength(20)]
        public string Descripcion { get; set; }

        [Required]
        public int Estatus { get; set; }
    }
}