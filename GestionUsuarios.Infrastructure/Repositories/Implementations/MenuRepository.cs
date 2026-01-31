using GestionUsuarios.Domain.Entities;
using GestionUsuarios.Infrastructure.Data;
using GestionUsuarios.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionUsuarios.Infrastructure.Repositories.Implementations
{
    public class MenuRepository : IMenuRepository
    {
        private readonly ApplicationDbContext _context;

        public MenuRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Menu> GetByIdAsync(int id)
        {
            return await _context.Menus
                .Include(m => m.SubMenus)
                .Include(m => m.MenuPadre)
                .FirstOrDefaultAsync(m => m.IdMenu == id);
        }

        public async Task<IEnumerable<Menu>> GetAllAsync()
        {
            return await _context.Menus
                .Include(m => m.SubMenus)
                .Include(m => m.MenuPadre)
                .Where(m => m.IdMenuPadre == null) // Solo menús padres
                .ToListAsync();
        }

        public async Task<IEnumerable<Menu>> GetMenusByRolIdAsync(int idRol)
        {
            return await (from m in _context.Menus
                          join rm in _context.Set<RolMenu>() on m.IdMenu equals rm.IdMenu
                          where rm.IdRol == idRol && m.Estatus == 1
                          orderby m.IdMenu
                          select m).ToListAsync();
        }

        public async Task<IEnumerable<Menu>> GetMenusByUsuarioIdAsync(int idUsuario)
        {
            return await (from m in _context.Menus
                          join rm in _context.Set<RolMenu>() on m.IdMenu equals rm.IdMenu
                          join u in _context.Usuarios on rm.IdRol equals u.IdRolUsuario
                          where u.IdUsuario == idUsuario && m.Estatus == 1 && u.Estatus == 1
                          orderby m.IdMenu
                          select m).Distinct().ToListAsync();
        }

        public async Task<IEnumerable<Menu>> GetMenusPadresAsync()
        {
            return await _context.Menus
                .Where(m => m.IdMenuPadre == null && m.Estatus == 1)
                .OrderBy(m => m.IdMenu)
                .ToListAsync();
        }

        public async Task<IEnumerable<Menu>> GetSubMenusByParentIdAsync(int idMenuPadre)
        {
            return await _context.Menus
                .Where(m => m.IdMenuPadre == idMenuPadre && m.Estatus == 1)
                .OrderBy(m => m.IdMenu)
                .ToListAsync();
        }

        public async Task AddAsync(Menu menu)
        {
            await _context.Menus.AddAsync(menu);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Menu menu)
        {
            _context.Menus.Update(menu);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var menu = await GetByIdAsync(id);
            if (menu != null)
            {
                _context.Menus.Remove(menu);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Menus.AnyAsync(m => m.IdMenu == id);
        }
    }
}