using GestionUsuarios.Application.DTOs.Usuario;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GestionUsuarios.Application.Interfaces
{
    public interface IUsuarioService
    {
        Task<UsuarioDto> GetByIdAsync(int id);
        Task<IEnumerable<UsuarioDto>> GetAllAsync();
        Task CreateAsync(UsuarioCreateDto usuarioDto);
        Task UpdateAsync(int id, UsuarioUpdateDto usuarioDto);
        Task DeleteAsync(int id);
    }
}