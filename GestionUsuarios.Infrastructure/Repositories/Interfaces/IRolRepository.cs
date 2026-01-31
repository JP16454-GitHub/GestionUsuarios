using GestionUsuarios.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GestionUsuarios.Infrastructure.Repositories.Interfaces
{
    public interface IRolRepository
    {
        Task<Rol> GetByIdAsync(int id);
        Task<IEnumerable<Rol>> GetAllAsync();
        Task AddAsync(Rol rol);
        Task UpdateAsync(Rol rol);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Menu>> GetMenusByRolIdAsync(int idRol);
    }
}