using System.ComponentModel.DataAnnotations;

namespace GestionUsuarios.Application.DTOs.Menu
{
    public class MenuUpdateDto
    {
        [Required]
        [MaxLength(50)]
        public string Descripcion { get; set; }

        public int? IdMenuPadre { get; set; }

        [MaxLength(50)]
        public string Url { get; set; }

        public int? Estatus { get; set; }
    }
}