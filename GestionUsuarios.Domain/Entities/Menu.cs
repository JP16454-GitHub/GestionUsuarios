using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionUsuarios.Domain.Entities
{
    public class Menu
    {
        [Key]
        public int IdMenu { get; set; }

        [MaxLength(50)]
        public string Descripcion { get; set; }

        public int? IdMenuPadre { get; set; }

        [MaxLength(50)]
        public string Url { get; set; }

        public int? Estatus { get; set; }

        [ForeignKey("IdMenuPadre")]
        public virtual Menu MenuPadre { get; set; }

        public virtual ICollection<Menu> SubMenus { get; set; }
    }
}