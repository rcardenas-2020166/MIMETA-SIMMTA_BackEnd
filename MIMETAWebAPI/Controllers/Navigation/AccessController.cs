using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIMETAWebAPI.Application.Navigation.Interface;
using MIMETAWebAPI.Application.Auth.DTO;
using MIMETAWebAPI.Application.Auth.Interface;
using System.IdentityModel.Tokens.Jwt;
using MIMETAWebAPI.Application.Navigation.DTO;

namespace MIMETAWebAPI.Controllers.Navigation
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccessController : ControllerBase
    {
        private readonly IAccessService _accessService;
        private readonly IUserSessionService _userSessionService;

        public AccessController(IAccessService accessService, IUserSessionService userSessionService)
        {
            _accessService = accessService;
            _userSessionService = userSessionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetModulesWithMenus()
        {
            var result = await _accessService.GetAllModulesWithMenusAsync();
            return Ok(result);
        }

        [Authorize]
        [HttpGet("menus-by-role")]
        public async Task<IActionResult> GetMenusByRole()
        {
            var roleIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimConstants.RoleId);
            var allClaims = User.Claims.ToList();
            if (roleIdClaim == null)
                return Unauthorized();

            if (!int.TryParse(roleIdClaim.Value, out int roleId))
                return BadRequest("El claim de rol no es válido.");

            var modules = await _accessService.GetModulesWithMenusByRoleAsync(roleId);
            return Ok(modules);
        }

        [Authorize]
        [HttpGet("modules-by-role")]
        public async Task<IActionResult> GetModulesByRole()
        {
            var roleIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimConstants.RoleId);
            var allClaims = User.Claims.ToList();
            if (roleIdClaim == null)
                return Unauthorized();

            if (!int.TryParse(roleIdClaim.Value, out int roleId))
                return BadRequest("El claim de rol no es válido.");

            var modules = await _accessService.GetAllModulesWithMenusAsync();
            return Ok(modules);
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var sessionId = ExtractSessionIdFromToken(Request.Headers["Authorization"]);
                
                if (!string.IsNullOrEmpty(sessionId))
                {
                    await _userSessionService.DeactivateSessionAsync(sessionId);
                }

                return Ok(new { message = "Logout exitoso" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        private string ExtractSessionIdFromToken(string authHeader)
        {
            try
            {
                var token = authHeader.Split(" ").Last();
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(token) as JwtSecurityToken;
                return jsonToken?.Claims.FirstOrDefault(x => x.Type == "SessionId")?.Value;
            }
            catch
            {
                return null;
            }
        }

        [Authorize]
        [HttpPost("createmodule")]
        public async Task<IActionResult> CreateModule([FromBody] ActionsAccessModuleDto moduleDto)
        {
            if (moduleDto == null || string.IsNullOrWhiteSpace(moduleDto.ModuleName))
                return BadRequest("Datos inválidos");

            try
            {
                await _accessService.AddAsync(moduleDto);
                return Ok(new { message = "Módulo creado exitosamente." });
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

        [Authorize]
        [HttpPut("updatemodule/{moduleId}")]
        public async Task<IActionResult> UpdateModule(int moduleId, [FromBody] ActionsAccessModuleDto moduleDto)
        {
            if (moduleDto == null || string.IsNullOrWhiteSpace(moduleDto.ModuleName))
                return BadRequest("Datos inválidos");
            try
            {
                await _accessService.UpdateAsync(moduleId, moduleDto);
                return Ok(new { message = "Módulo actualizado exitosamente." });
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

        [Authorize]
        [HttpPut("updatemodulesorder")]
        public async Task<IActionResult> UpdateModulesOrder([FromBody] List<UpdateModulesOrderDto> moduleOrders)
        {
            if (moduleOrders == null || !moduleOrders.Any())
                return BadRequest("Datos inválidos");

            try
            {
                await _accessService.UpdateModulesOrderAsync(moduleOrders);
                return Ok(new { message = "Orden de módulos actualizado exitosamente." });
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

        [Authorize]
        [HttpDelete("deletemodule/{moduleId}")]
        public async Task<IActionResult> DeleteModule(int moduleId)
        {
            if (moduleId <= 0)
                return BadRequest(new { error = "ID de módulo inválido." });

            try
            {
                await _accessService.DeleteAsync(moduleId);
                return Ok(new { message = "Módulo eliminado exitosamente." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [Authorize]
        [HttpPost("createmenu")]
        public async Task<IActionResult> CreateMenu([FromBody] ActionsAccessMenuDto menuDto)
        {
            if (menuDto == null || string.IsNullOrWhiteSpace(menuDto.MenuName))
                return BadRequest("Datos inválidos");

            try
            {
                await _accessService.AddAsync(menuDto);
                return Ok(new { message = "Menú creado exitosamente." });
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

        [Authorize]
        [HttpPut("updatemenu/{menuId}")]
        public async Task<IActionResult> UpdateMenu(int menuId, [FromBody] ActionsAccessMenuDto menuDto)
        {
            if (menuDto == null || string.IsNullOrWhiteSpace(menuDto.MenuName))
                return BadRequest("Datos inválidos");
            try
            {
                await _accessService.UpdateAsync(menuId, menuDto);
                return Ok(new { message = "Menú actualizado exitosamente." });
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

        [Authorize]
        [HttpDelete("deleteMenu/{menuId}")]
        public async Task<IActionResult> DeleteMenu(int menuId)
        {
            if (menuId <= 0)
                return BadRequest(new { error = "ID de menú inválido." });

            try
            {
                await _accessService.DeleteMenuAsync(menuId);
                return Ok(new { message = "Menú eliminado exitosamente." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

    }
}
