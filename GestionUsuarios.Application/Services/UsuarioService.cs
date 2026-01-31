using GestionUsuarios.Application.DTOs.Usuario;
using GestionUsuarios.Application.Interfaces;
using GestionUsuarios.Domain.Entities;
using GestionUsuarios.Infrastructure.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GestionUsuarios.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<UsuarioDto> GetByIdAsync(int id)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);
            if (usuario == null) return null;

            return MapToDto(usuario);
        }

        public async Task<IEnumerable<UsuarioDto>> GetAllAsync()
        {
            var usuarios = await _usuarioRepository.GetAllAsync();
            var usuariosDto = new List<UsuarioDto>();

            foreach (var usuario in usuarios)
            {
                usuariosDto.Add(MapToDto(usuario));
            }

            return usuariosDto;
        }

        public async Task CreateAsync(UsuarioCreateDto usuarioDto)
        {
            var existingUser = await _usuarioRepository.GetByUsernameAsync(usuarioDto.Usuario);
            if (existingUser != null)
                throw new InvalidOperationException("El nombre de usuario ya existe");

            var hashedPassword = HashPassword(usuarioDto.Password);

            var usuario = new Usuario
            {
                UsuarioName = usuarioDto.Usuario,
                Password = hashedPassword,
                Nombre = usuarioDto.Nombre,
                IdRolUsuario = usuarioDto.IdRolUsuario,
                Estatus = usuarioDto.Estatus
            };

            await _usuarioRepository.AddAsync(usuario);
        }

        public async Task UpdateAsync(int id, UsuarioUpdateDto usuarioDto)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);
            if (usuario == null)
                throw new KeyNotFoundException("Usuario no encontrado");

            usuario.Nombre = usuarioDto.Nombre;
            usuario.IdRolUsuario = usuarioDto.IdRolUsuario;
            usuario.Estatus = usuarioDto.Estatus;

            if (!string.IsNullOrEmpty(usuarioDto.Password))
            {
                usuario.Password = HashPassword(usuarioDto.Password);
            }

            await _usuarioRepository.UpdateAsync(usuario);
        }

        public async Task DeleteAsync(int id)
        {
            if (!await _usuarioRepository.ExistsAsync(id))
                throw new KeyNotFoundException("Usuario no encontrado");

            await _usuarioRepository.DeleteAsync(id);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        private UsuarioDto MapToDto(Usuario usuario)
        {
            return new UsuarioDto
            {
                IdUsuario = usuario.IdUsuario,
                Usuario = usuario.UsuarioName,
                Nombre = usuario.Nombre,
                IdRolUsuario = usuario.IdRolUsuario,
                RolDescripcion = usuario.RolName?.Descripcion,
                Estatus = usuario.Estatus
            };
        }
    }
}