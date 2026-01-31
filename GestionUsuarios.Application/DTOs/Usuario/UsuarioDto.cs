namespace GestionUsuarios.Application.DTOs.Usuario
{
    public class UsuarioDto
    {
        public int IdUsuario { get; set; }
        public string Usuario { get; set; }
        public string Nombre { get; set; }
        public int IdRolUsuario { get; set; }
        public string RolDescripcion { get; set; }
        public int Estatus { get; set; }
    }
}