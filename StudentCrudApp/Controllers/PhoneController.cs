using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrudApp.DTOs.Phone;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;

namespace StudentCrudApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PhoneController : ControllerBase
    {
        private readonly IPhoneService _phoneService;

        public PhoneController(IPhoneService phoneService) 
        { 
            _phoneService = phoneService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPhonesAsync()
        {
            Respuesta<List<Phone>> response = await _phoneService.GetAllAsync();

            if (response.Status != 200) return NotFound(response);

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPhoneByIdAsync(int id)
        {
            Respuesta<Phone> response = await _phoneService.GetByIdAsync(id);

            if (response.Contenido != null) return NotFound(response);

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePhoneAsync([FromBody] CreatePhoneDTO createPhone)
        {
            Respuesta<Phone> response = await _phoneService.AddAsync(createPhone);

            if (response.Status != 200) return BadRequest(response);

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePhoneAsync(int id, [FromBody] UpdatePhoneDTO updatePhone)
        {
            Respuesta<Phone> response = await _phoneService.UpdateAsync(id, updatePhone);

            if (response.Status != 200) return BadRequest(response);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePhoneAsync(int id)
        {
            Respuesta<bool> response = await _phoneService.DeleteByIdAsync(id);

            if (response.Status != 200) return BadRequest(response);

            return Ok(response);
        }
    }
}
