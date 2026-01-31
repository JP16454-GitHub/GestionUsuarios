using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionUsuarios.Domain.Entities
{
    public class RolMenu
    {
        [Key]
        public int IdRolMenu { get; set; }

        [Required]
        public int IdRol { get; set; }

        [Required]
        public int IdMenu { get; set; }

        [ForeignKey("IdRol")]
        public virtual Rol Rol { get; set; }

        [ForeignKey("IdMenu")]
        public virtual Menu Menu { get; set; }
    }
}