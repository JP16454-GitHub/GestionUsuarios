using GestionUsuarios.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GestionUsuarios.Infrastructure.Repositories.Interfaces
{
    public interface IMenuRepository
    {
        Task<Menu> GetByIdAsync(int id);
        Task<IEnumerable<Menu>> GetAllAsync();
        Task<IEnumerable<Menu>> GetMenusByRolIdAsync(int idRol);
        Task<IEnumerable<Menu>> GetMenusByUsuarioIdAsync(int idUsuario);
        Task<IEnumerable<Menu>> GetMenusPadresAsync();
        Task<IEnumerable<Menu>> GetSubMenusByParentIdAsync(int idMenuPadre);
        Task AddAsync(Menu menu);
        Task UpdateAsync(Menu menu);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}