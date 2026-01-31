using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestionUsuarios.Domain.Entities
{
    public class Rol
    {
        [Key]
        public int IdRol { get; set; }

        [Required]
        [MaxLength(20)]
        public string Descripcion { get; set; }

        [Required]
        public int Estatus { get; set; }

        public virtual ICollection<Usuario> Usuarios { get; set; }
    }
}