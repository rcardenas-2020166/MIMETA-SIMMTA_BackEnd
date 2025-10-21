using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIMETAWebAPI.Application.Catalogs.DTO;
using MIMETAWebAPI.Application.Catalogs.Interfaces;

namespace MIMETAWebAPI.Controllers.Catalogs
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BankController : ControllerBase
    {
        private readonly IBankService _bankService;

        public BankController(IBankService bankService) 
        {
            _bankService = bankService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() 
        {
            var banks = await _bankService.GetAllAsync();
            return Ok(banks);
        }

        [HttpGet("counter")]
        public async Task<IActionResult> GetCounter() 
        {
            var counter = await _bankService.GetCounterBankStateAsync();
            return Ok(counter);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BankDto bank)
        {
            if (bank is null || string.IsNullOrWhiteSpace(bank.BankName))
                return BadRequest("Datos inválidos");
            try
            {
                await _bankService.AddAsync(bank);
                return Ok(new { message = "Banco creado exitosamente." });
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
        public async Task<IActionResult> Delete([FromBody] List<int> bankIds)
        {
            if (bankIds is null || !bankIds.Any())
                return BadRequest(new { error = "No se proporcionaron bancos para eliminar." });

            try
            {
                await _bankService.DeleteAsync(bankIds);

                var message = bankIds.Count == 1
                    ? "Banco eliminado exitosamente."
                    : "Bancos eliminados exitosamente.";

                return Ok(new { message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPut("{bankId}")]
        public async Task<IActionResult> Update(int bankId, [FromBody] BankDto bank)
        {
            if (bank == null || string.IsNullOrWhiteSpace(bank.BankName))
                return BadRequest("Datos inválidos");
            try
            {
                await _bankService.UpdateAsync(bankId, bank);
                return Ok(new { message = "Banco actualizado exitosamente." });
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
