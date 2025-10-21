using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Catalogs.Interfaces;

namespace MIMETAWebAPI.Controllers.Catalogs
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AgencyController : ControllerBase
    {
        private readonly IAgencyService _agencyService;

        public AgencyController(IAgencyService agencyService)
        {
            _agencyService = agencyService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() 
        {
            var agencies = await _agencyService.GetAllAsync();
            return Ok(agencies);
        }

        [HttpGet("actives")]
        public async Task<IActionResult> GetAllActives()
        {
            var agencies = await _agencyService.GetAllActivesAsync();
            return Ok(agencies);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAgencyRequest request)
        {
            if (request.Agency is null || string.IsNullOrWhiteSpace(request.Agency.AgencyName))
                return BadRequest("Datos inválidos");

            try
            {
                var result = await _agencyService.AddAsync(request);

                return Ok(new
                {
                    result.Message,
                    CuentasAgregadas = result.AccountsAdded,
                    CuentasOmitidas = result.AccountsSkipped
                });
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
        public async Task<IActionResult> Delete([FromBody] List<int> agenciesIds)
        {
            if (agenciesIds is null || !agenciesIds.Any())
                return BadRequest(new { error = "No se proporcionaron agencias para eliminar." });

            try
            {
                await _agencyService.DeleteAsync(agenciesIds);

                var message = agenciesIds.Count == 1
                    ? "Agencia eliminada exitosamente."
                    : "Agencias eliminadas exitosamente.";

                return Ok(new { message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

    }
}
