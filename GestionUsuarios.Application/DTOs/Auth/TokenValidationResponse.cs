namespace GestionUsuarios.Application.DTOs.Auth
{
    public class TokenValidationResponse
    {
        public bool IsValid { get; set; }
        public string Message { get; set; }
        public DateTime? Expiration { get; set; }
        public string Usuario { get; set; }
        public string Rol { get; set; }
    }
}