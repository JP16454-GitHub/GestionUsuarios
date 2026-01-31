namespace GestionUsuarios.Application.DTOs.Auth
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public string Nombre { get; set; }
        public string Usuario { get; set; }
        public string Rol { get; set; }
        public int IdUsuario { get; set; }
        public int IdRol { get; set; }
        public DateTime Expiration { get; set; }
        public List<string> Permissions { get; set; } = new List<string>();
    }
}