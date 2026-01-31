using GestionUsuarios.Application.DTOs.Menu;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GestionUsuarios.Application.Interfaces
{
    public interface IMenuService
    {
        Task<IEnumerable<MenuDto>> GetAllMenusAsync();
        Task<IEnumerable<MenuDto>> GetMenusByRolAsync(int idRol);
        Task<IEnumerable<MenuDto>> GetMenusByUsuarioAsync(int idUsuario);
        Task<MenuDto> GetByIdAsync(int id);
        Task CreateAsync(MenuCreateDto menuDto);
        Task UpdateAsync(int id, MenuUpdateDto menuDto);
        Task DeleteAsync(int id);
    }
}