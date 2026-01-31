using GestionUsuarios.Application.DTOs.Menu;
using GestionUsuarios.Application.DTOs.Rol;
using GestionUsuarios.Application.Interfaces;
using GestionUsuarios.Domain.Entities;
using GestionUsuarios.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GestionUsuarios.Application.Services
{
    public class RolService : IRolService
    {
        private readonly IRolRepository _rolRepository;

        public RolService(IRolRepository rolRepository)
        {
            _rolRepository = rolRepository;
        }

        public async Task<RolDto> GetByIdAsync(int id)
        {
            var rol = await _rolRepository.GetByIdAsync(id);
            if (rol == null) return null;

            return MapToDto(rol);
        }

        public async Task<IEnumerable<RolDto>> GetAllAsync()
        {
            var roles = await _rolRepository.GetAllAsync();
            var rolesDto = new List<RolDto>();

            foreach (var rol in roles)
            {
                rolesDto.Add(MapToDto(rol));
            }

            return rolesDto;
        }

        public async Task CreateAsync(RolCreateDto rolDto)
        {
            var rol = new Rol
            {
                Descripcion = rolDto.Descripcion,
                Estatus = rolDto.Estatus
            };

            await _rolRepository.AddAsync(rol);
        }

        public async Task UpdateAsync(int id, RolUpdateDto rolDto)
        {
            var rol = await _rolRepository.GetByIdAsync(id);
            if (rol == null)
                throw new KeyNotFoundException("Rol no encontrado");

            rol.Descripcion = rolDto.Descripcion;
            rol.Estatus = rolDto.Estatus;

            await _rolRepository.UpdateAsync(rol);
        }

        public async Task DeleteAsync(int id)
        {
            if (!await _rolRepository.ExistsAsync(id))
                throw new KeyNotFoundException("Rol no encontrado");

            await _rolRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<MenuDto>> GetMenusByRolIdAsync(int idRol)
        {
            var menus = await _rolRepository.GetMenusByRolIdAsync(idRol);
            var menusDto = new List<MenuDto>();

            foreach (var menu in menus)
            {
                menusDto.Add(MapMenuToDto(menu));
            }

            return menusDto;
        }

        private RolDto MapToDto(Rol rol)
        {
            return new RolDto
            {
                IdRol = rol.IdRol,
                Descripcion = rol.Descripcion,
                Estatus = rol.Estatus,
                CantidadUsuarios = rol.Usuarios?.Count ?? 0
            };
        }

        private MenuDto MapMenuToDto(Menu menu)
        {
            return new MenuDto
            {
                IdMenu = menu.IdMenu,
                Descripcion = menu.Descripcion,
                IdMenuPadre = menu.IdMenuPadre,
                Url = menu.Url,
                Estatus = menu.Estatus
            };
        }
    }
}