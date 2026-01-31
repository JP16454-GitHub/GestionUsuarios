namespace GestionUsuarios.Application.DTOs.Auth
{
    public class RegisterResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int UsuarioId { get; set; }
    }
}