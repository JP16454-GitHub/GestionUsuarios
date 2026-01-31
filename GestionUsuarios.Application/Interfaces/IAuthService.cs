using GestionUsuarios.Application.DTOs.Auth;
using System.Threading.Tasks;

namespace GestionUsuarios.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<RegisterResponse> RegisterAsync(RegisterRequest request);
        Task<bool> ChangePasswordAsync(int usuarioId, ChangePasswordRequest request);
        Task<bool> ResetPasswordAsync(string username, string newPassword);
        bool VerifyPassword(string password, string hashedPassword);
    }
}