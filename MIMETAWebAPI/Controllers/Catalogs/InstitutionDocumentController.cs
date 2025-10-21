using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Catalogs.Interfaces;

namespace MIMETAWebAPI.Controllers.Catalogs
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InstitutionDocumentController : ControllerBase
    {
        private readonly IInstitutionDocumentService _institutionDocumentService;

        public InstitutionDocumentController(IInstitutionDocumentService institutionDocumentService)
        {
            _institutionDocumentService = institutionDocumentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var institutionDocuments = await _institutionDocumentService.GetAllAsync();
            return Ok(institutionDocuments);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InstitutionDocumentDto institutionDocument)
        {
            if (institutionDocument is null || string.IsNullOrWhiteSpace(institutionDocument.InstitutionDocumentName))
                return BadRequest("Datos inválidos");
            try
            {
                await _institutionDocumentService.AddAsync(institutionDocument);
                return Ok(new { message = "Institución creada exitosamente." });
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
