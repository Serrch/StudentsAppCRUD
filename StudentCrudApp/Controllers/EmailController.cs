using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrudApp.DTOs.Email;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;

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
            Respuesta<List<Email>> response = await _emailService.GetAllAsync();

            if (response.Status != 200) return NotFound(response);

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmailByIdAsync(int id)
        {
            Respuesta<Email> response = await _emailService.GetByIdAsync(id);

            if (response.Contenido == null) return NotFound(response);

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmailAsync([FromBody] CreateEmailDTO createEmail)
        {
            Respuesta<Email> response = await _emailService.AddAsync(createEmail);

            if(response.Status != 200) return BadRequest(response);

            return Ok(response);

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmailAsync(int id, [FromBody] UpdateEmailDTO updateEmail)
        {
            Respuesta<Email> response = await _emailService.UpdateAsync(id, updateEmail);

            if (response.Status != 200) return BadRequest(response);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmailAsync(int id)
        {
            Respuesta<bool> response = await _emailService.DeleteByIdAsync(id);

            if (response.Status != 200) return BadRequest(response);

            return Ok(response);
        }

    }
}
