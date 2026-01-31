using System.Collections.Generic;

namespace GestionUsuarios.Application.DTOs.Menu
{
    public class MenuDto
    {
        public int IdMenu { get; set; }
        public string Descripcion { get; set; }
        public int? IdMenuPadre { get; set; }
        public string Url { get; set; }
        public int? Estatus { get; set; }
        public List<MenuDto> SubMenus { get; set; }
    }
}