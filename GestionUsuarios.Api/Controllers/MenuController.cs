using GestionUsuarios.Application.DTOs.Menu;
using GestionUsuarios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GestionUsuarios.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MenuController : ControllerBase
    {
        private readonly IMenuService _menuService;

        public MenuController(IMenuService menuService)
        {
            _menuService = menuService;
        }

        [HttpGet("by-rol/{idRol}")]
        public async Task<IActionResult> GetMenusByRol(int idRol)
        {
            var menus = await _menuService.GetMenusByRolAsync(idRol);
            return Ok(menus);
        }

        [HttpGet("user-menu")]
        public async Task<IActionResult> GetCurrentUserMenu()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var menus = await _menuService.GetMenusByUsuarioAsync(userId);
            return Ok(menus);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllMenus()
        {
            var menus = await _menuService.GetAllMenusAsync();
            return Ok(menus);
        }
    }
}