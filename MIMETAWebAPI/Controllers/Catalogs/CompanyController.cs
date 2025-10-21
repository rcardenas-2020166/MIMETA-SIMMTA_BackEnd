using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Catalogs.Interfaces;

namespace MIMETAWebAPI.Controllers.Catalogs
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;

        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var companies = await _companyService.GetAllAsync();
            return Ok(companies);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CompanyDto company)
        {
            if (company == null || string.IsNullOrWhiteSpace(company.CompanyName))
                return BadRequest("Datos inválidos");

            try
            {
                await _companyService.AddAsync(company);
                return Ok(new { message = "Empresa creada exitosamente." });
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
        public async Task<IActionResult> Delete([FromBody] List<long> companiesIds)
        {
            if (companiesIds == null || !companiesIds.Any())
                return BadRequest(new { error = "No se proporcionaron empresas para eliminar." });

            try
            {
                await _companyService.DeleteAsync(companiesIds);
                return Ok(new { message = "Empresa eliminada exitosamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }


        [HttpPut("{companyId}")]
        public async Task<IActionResult> Update(long companyId, [FromBody] CompanyDto companyDto)
        {
            if (companyDto == null || string.IsNullOrWhiteSpace(companyDto.CompanyName))
                return BadRequest("Datos inválidos");

            try
            {
                await _companyService.UpdateAsync(companyId, companyDto);
                return Ok(new { message = "Empresa actualizado exitosamente." });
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
