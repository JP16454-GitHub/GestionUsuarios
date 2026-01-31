namespace GestionUsuarios.Application.DTOs.Rol
{
    public class RolDto
    {
        public int IdRol { get; set; }
        public string Descripcion { get; set; }
        public int Estatus { get; set; }
        public int CantidadUsuarios { get; set; }
    }
}