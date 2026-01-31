using GestionUsuarios.Application.DTOs.Menu;
using GestionUsuarios.Application.DTOs.Rol;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GestionUsuarios.Application.Interfaces
{
    public interface IRolService
    {
        Task<RolDto> GetByIdAsync(int id);
        Task<IEnumerable<RolDto>> GetAllAsync();
        Task CreateAsync(RolCreateDto rolDto);
        Task UpdateAsync(int id, RolUpdateDto rolDto);
        Task DeleteAsync(int id);
        Task<IEnumerable<MenuDto>> GetMenusByRolIdAsync(int idRol);
    }
}