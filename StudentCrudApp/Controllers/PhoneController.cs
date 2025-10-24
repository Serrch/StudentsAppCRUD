using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrudApp.DTOs.Phone;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;
using StudentCrudApp.Utils;

namespace StudentCrudApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PhoneController : ControllerBase
    {
        private readonly IPhoneService _phoneService;

        public PhoneController(IPhoneService phoneService) { 
            _phoneService = phoneService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPhonesAsync()
        {
            List<Phone> listaPhones = await _phoneService.GetAllAsync();

            if(listaPhones.Count == 0) return NotFound(RespuestaFactory.Fail("Error al obtener la lista de telefonos", 404));

            return Ok(RespuestaFactory.Ok("Telefonos consultados exitosamente", listaPhones));

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPhoneByIdAsync(int id)
        {
            Phone phone = await _phoneService.GetByIdAsync(id);

            if (phone == null) return NotFound(RespuestaFactory.Fail($"No se encontro el telefono con la ID: {id}", 404));
            return Ok(RespuestaFactory.Ok("Telefono encontrado", phone));
        }

        [HttpPost]
        public async Task<IActionResult> CreatePhoneAsync([FromBody] CreatePhoneDTO createPhone)
        {
            bool existsStudentId = await _phoneService.ExistsStudentIdAsync(createPhone.student_id);
            if (!existsStudentId) return NotFound(RespuestaFactory.Fail($"La ID: {createPhone.student_id} no corresponde a algun estudiante", 404));

            bool success = await _phoneService.AddAsync(createPhone);

            if (!success) return BadRequest(RespuestaFactory.Fail("Ocurrio un error al intentar crear el telefono", 400));

            return Ok(RespuestaFactory.Ok("Telefono creado exitosamente", createPhone));

        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdatePhoneAsync(int id, [FromBody] UpdatePhoneDTO updatePhone)
        {
            bool existById = await _phoneService.ExistsByIdAsync(id);
            if (!existById) return NotFound(RespuestaFactory.Fail($"La ID: {id} no corresponde a algun registro", 404));

            bool success = await _phoneService.UpdateAsync(id, updatePhone);

            if (!success) return BadRequest(RespuestaFactory.Fail("Ocurrio un error al intentar actualizar el telefono", 400));

            return Ok(RespuestaFactory.Ok("Telefono actualizado exitosamente", updatePhone));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePhoneAsync(int id)
        {
            bool existById = await _phoneService.ExistsByIdAsync(id);
            if (!existById) return NotFound(RespuestaFactory.Fail($"La ID: {id} no corresponde a algun registro", 404));

            bool success = await _phoneService.DeleteAsync(id);

            if (!success) return BadRequest(RespuestaFactory.Fail($"Ocurrio un error al intentar borrar el telefono", 400));

            return Ok(RespuestaFactory.Ok("Telefono borrado exitosamente"));

        }
    }
}
