using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrudApp.DTOs.Email;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;
using StudentCrudApp.Utils;

namespace StudentCrudApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService) 
        { 
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<IActionResult> GetEmailsAsync()
        {
            try
            {
                List<Email> listaEmails = await _emailService.GetAllAsync();

                if (listaEmails.Count == 0) return NotFound(RespuestaFactory.Fail("Error al obtener la lista de emails", 404));

                return Ok(RespuestaFactory.Ok("Emails consultados exitosamente", listaEmails));
            }
            catch (Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar consultar los emails: {ex.Message}", 500));
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmailByIdAsync(int id)
        {
            try
            {
                Email email = await _emailService.GetByIdAsync(id);

                if (email == null) return NotFound(RespuestaFactory.Fail($"No se encontro el email con la ID: {id}", 404));
                return Ok(RespuestaFactory.Ok("Email encontrado", email));
            }
            catch (Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar consultar el email: {ex.Message}", 500));
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmailAsync([FromBody] CreateEmailDTO createEmail)
        {
            try
            {
                bool existsStudentId = await _emailService.ExistsStudentIdAsync(createEmail.student_id);
                if (!existsStudentId) return NotFound(RespuestaFactory.Fail($"La ID: {createEmail.student_id} no corresponde a algun estudiante", 404));

                bool success = await _emailService.AddAsync(createEmail);

                if (!success) return BadRequest(RespuestaFactory.Fail("Ocurrio un error al intentar crear el email", 400));

                return Ok(RespuestaFactory.Ok("Email creado exitosamente", createEmail));
            }
            catch (Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar crear el email: {ex.Message}", 500));
            }

        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateEmailAsync(int id, [FromBody] UpdateEmailDTO updateEmail)
        {
            try
            {

                bool existById = await _emailService.ExistsByIdAsync(id);
                if (!existById) return NotFound(RespuestaFactory.Fail($"La ID: {id} no corresponde a algun registro", 404));

                bool success = await _emailService.UpdateAsync(id, updateEmail);

                if (!success) return BadRequest(RespuestaFactory.Fail("Ocurrio un error al intentar actualizar el email", 400));

                return Ok(RespuestaFactory.Ok("Email actualizado exitosamente", updateEmail));
            }
            catch (Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar actualizar el email: {ex.Message}", 500));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmailAsync(int id)
        {
            try
            {
                bool existById = await _emailService.ExistsByIdAsync(id);
                if (!existById) return NotFound(RespuestaFactory.Fail($"La ID: {id} no corresponde a algun registro", 404));

                bool success = await _emailService.DeleteAsync(id);

                if (!success) return BadRequest(RespuestaFactory.Fail($"Ocurrio un error al intentar borrar el email", 400));

                return Ok(RespuestaFactory.Ok("Email borrado exitosamente"));
            }
            catch (Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar borrar el email: {ex.Message}", 500));
            }
        }

    }
}
