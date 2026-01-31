using GestionUsuarios.Application.DTOs.Menu;
using GestionUsuarios.Application.Interfaces;
using GestionUsuarios.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionUsuarios.Application.Services
{
    public class MenuService : IMenuService
    {
        private readonly IMenuRepository _menuRepository;

        public MenuService(IMenuRepository menuRepository)
        {
            _menuRepository = menuRepository;
        }

        public async Task<IEnumerable<MenuDto>> GetAllMenusAsync()
        {
            var menus = await _menuRepository.GetAllAsync();
            return BuildMenuTree(menus);
        }

        public async Task<IEnumerable<MenuDto>> GetMenusByRolAsync(int idRol)
        {
            var menus = await _menuRepository.GetMenusByRolIdAsync(idRol);
            return BuildMenuTree(menus);
        }

        public async Task<IEnumerable<MenuDto>> GetMenusByUsuarioAsync(int idUsuario)
        {
            var menus = await _menuRepository.GetMenusByUsuarioIdAsync(idUsuario);
            return BuildMenuTree(menus);
        }

        public async Task<MenuDto> GetByIdAsync(int id)
        {
            var menu = await _menuRepository.GetByIdAsync(id);
            if (menu == null) return null;

            return MapToDto(menu);
        }

        public async Task CreateAsync(MenuCreateDto menuDto)
        {
            var menu = new Domain.Entities.Menu
            {
                Descripcion = menuDto.Descripcion,
                IdMenuPadre = menuDto.IdMenuPadre,
                Url = menuDto.Url,
                Estatus = menuDto.Estatus
            };

            await _menuRepository.AddAsync(menu);
        }

        public async Task UpdateAsync(int id, MenuUpdateDto menuDto)
        {
            var menu = await _menuRepository.GetByIdAsync(id);
            if (menu == null)
                throw new KeyNotFoundException("Menú no encontrado");

            menu.Descripcion = menuDto.Descripcion;
            menu.IdMenuPadre = menuDto.IdMenuPadre;
            menu.Url = menuDto.Url;
            menu.Estatus = menuDto.Estatus;

            await _menuRepository.UpdateAsync(menu);
        }

        public async Task DeleteAsync(int id)
        {
            if (!await _menuRepository.ExistsAsync(id))
                throw new KeyNotFoundException("Menú no encontrado");

            await _menuRepository.DeleteAsync(id);
        }

        private IEnumerable<MenuDto> BuildMenuTree(IEnumerable<Domain.Entities.Menu> menus)
        {
            var menuDtos = menus.Select(MapToDto).ToList();
            var menuTree = new List<MenuDto>();

            // Primero agregamos los menús padres (sin padre)
            var padres = menuDtos.Where(m => m.IdMenuPadre == null).ToList();

            foreach (var padre in padres)
            {
                // Buscamos los hijos de este padre
                padre.SubMenus = menuDtos
                    .Where(m => m.IdMenuPadre == padre.IdMenu)
                    .OrderBy(m => m.IdMenu)
                    .ToList();

                menuTree.Add(padre);
            }

            return menuTree.OrderBy(m => m.IdMenu).ToList();
        }

        private MenuDto MapToDto(Domain.Entities.Menu menu)
        {
            return new MenuDto
            {
                IdMenu = menu.IdMenu,
                Descripcion = menu.Descripcion,
                IdMenuPadre = menu.IdMenuPadre,
                Url = menu.Url,
                Estatus = menu.Estatus,
                SubMenus = new List<MenuDto>()
            };
        }
    }
}