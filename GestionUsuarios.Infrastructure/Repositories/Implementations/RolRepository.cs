using GestionUsuarios.Domain.Entities;
using GestionUsuarios.Infrastructure.Data;
using GestionUsuarios.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionUsuarios.Infrastructure.Repositories.Implementations
{
    public class RolRepository : IRolRepository
    {
        private readonly ApplicationDbContext _context;

        public RolRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Rol> GetByIdAsync(int id)
        {
            return await _context.Roles
                .Include(r => r.Usuarios)
                .FirstOrDefaultAsync(r => r.IdRol == id);
        }

        public async Task<IEnumerable<Rol>> GetAllAsync()
        {
            return await _context.Roles
                .Include(r => r.Usuarios)
                .ToListAsync();
        }

        public async Task AddAsync(Rol rol)
        {
            await _context.Roles.AddAsync(rol);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Rol rol)
        {
            _context.Roles.Update(rol);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var rol = await GetByIdAsync(id);
            if (rol != null)
            {
                _context.Roles.Remove(rol);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Roles.AnyAsync(r => r.IdRol == id);
        }

        public async Task<IEnumerable<Menu>> GetMenusByRolIdAsync(int idRol)
        {
            // Esta consulta asume que hay una tabla RolMenu que relaciona roles con menús
            return await _context.Menus
                .Where(m => _context.Set<RolMenu>()
                    .Where(rm => rm.IdRol == idRol)
                    .Select(rm => rm.IdMenu)
                    .Contains(m.IdMenu))
                .ToListAsync();
        }
    }
}