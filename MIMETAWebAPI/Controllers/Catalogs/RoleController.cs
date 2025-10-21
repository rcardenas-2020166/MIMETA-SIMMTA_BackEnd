using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Catalogs.Interfaces;
using MIMETAWebAPI.Application.Catalogs.Service;

namespace MIMETAWebAPI.Controllers.Catalogs
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService) 
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() 
        {
            var roles = await _roleService.GetAllAsync();
            return Ok(roles);
        }

        [HttpGet("counter")]
        public async Task<IActionResult> GetCounter()
        {
            var counter = await _roleService.GetCounterRoleStateAsync();
            return Ok(counter);
        }

        [HttpGet("actives")]
        public async Task<IActionResult> GetAllActives()
        {
            var roles = await _roleService.GetAllActivesAsync();
            return Ok(roles);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRoleDto role)
        {
            if (role == null || string.IsNullOrWhiteSpace(role.RoleName))
                return BadRequest("Datos inválidos");

            try
            {
                await _roleService.AddAsync(role);
                return Ok(new { message = "Rol creado exitosamente." });
            }
            catch (ApplicationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor.");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] List<long> roleIds)
        {
            if (roleIds == null || !roleIds.Any())
                return BadRequest(new { error = "No se proporcionaron roles para eliminar." });

            try
            {
                await _roleService.DeleteAsync(roleIds);
                return Ok(new { message = "Roles eliminados exitosamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        [HttpPut("{roleId}")]
        public async Task<IActionResult> Update(long roleId, [FromBody] CreateRoleDto roleDto)
        {
            if (roleDto == null || string.IsNullOrWhiteSpace(roleDto.RoleName))
                return BadRequest("Datos inválidos");

            try
            {
                await _roleService.UpdateAsync(roleId, roleDto);
                return Ok(new { message = "Rol actualizado exitosamente." });
            }
            catch (ApplicationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor.");
            }
        }

    }
}
