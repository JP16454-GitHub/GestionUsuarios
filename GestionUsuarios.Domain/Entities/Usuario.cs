using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionUsuarios.Domain.Entities
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required]
        public int IdRolUsuario { get; set; }

        [Required]
        [MaxLength(250)]
        public string UsuarioName { get; set; }

        [Required]
        [MaxLength(250)]
        public string Password { get; set; }

        [Required]
        [MaxLength(250)]
        public string Nombre { get; set; }

        [Required]
        public int Estatus { get; set; }

        [ForeignKey("IdRolUsuario")]
        public virtual Rol RolName { get; set; }
    }
}