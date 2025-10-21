using Microsoft.AspNetCore.Mvc;
using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Catalogs.Interfaces;
using MIMETAWebAPI.Application.Auth.DTO;
using MIMETAWebAPI.Application.Auth .Interface;
using Microsoft.AspNetCore.Authorization;

namespace MIMETAWebAPI.Controllers.Catalogs
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IAuthService _authService;

        public UserController(IUserService userService, IAuthService authService)
        {
            _userService = userService;
            _authService = authService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("filter")]
        public async Task<IActionResult> GetFiltered([FromQuery] UserFilterDto filterDto)
        {
            try
            {
                var user = await _userService.GetFilteredAsync(filterDto);
                
                if (user == null)
                {
                    return BadRequest(new { message = "No se encontró ningún usuario con los criterios de búsqueda especificados." });
                }
                
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        [HttpGet("counter")]
        public async Task<IActionResult> GetCounter()
        {
            var counter = await _userService.GetCounterUserStateAsync();
            return Ok(counter);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserDto user)
        {
            await _userService.CreateUser(user);
            return Ok(new { message = "Usuario creado exitosamente." });
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] int userId)
        {
            if (userId <= 0)
                return BadRequest(new { error = "ID de usuario inválido para eliminar." });
            try
            {
                await _userService.DeleteUser(userId);

                var message = "Usuario eliminado exitosamente.";

                return Ok(new { message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPut("{userId}")]
        public async Task<IActionResult> Update(int userId, [FromBody] UserDto userDto)
        {
            if (userDto == null || string.IsNullOrWhiteSpace(userDto.Username))
                return BadRequest("Datos inválidos");
            try
            {
                await _userService.UpdateAsync(userId, userDto);
                return Ok(new { message = "Usuario actualizado exitosamente." });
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
        [HttpGet("get-qr-code-by-user")]
        public async Task<IActionResult> GetMenusByRole()
        {
            var idUserClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimConstants.UserId);
            if (idUserClaim == null)
                return Unauthorized();

            if (!int.TryParse(idUserClaim.Value, out int idUser))
                return BadRequest("El claim de id user no es válido.");

            var modules = await _userService.GetQrCodeUserByIdAsync(idUser);
            return Ok(modules);
        }

        [HttpGet("audit-login/{username}")]
        public async Task<IActionResult> GetAuditLoginByUsername(string username)
        {
            try
            {
                var auditLogins = await _userService.GetAuditLoginByUsernameAsync(username);
                
                if (auditLogins == null || !auditLogins.Any())
                {
                    return NotFound(new { message = "No se encontraron registros de auditoría de login para este usuario." });
                }
                
                return Ok(auditLogins);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        {
            try
            {
                await _userService.ChangePasswordAsync(changePasswordDto);
                return Ok(new { message = "Contraseña actualizada exitosamente." });
            }
            catch (ApplicationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
