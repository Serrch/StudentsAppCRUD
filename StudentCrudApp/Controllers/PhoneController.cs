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

        public PhoneController(IPhoneService phoneService) 
        { 
            _phoneService = phoneService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPhonesAsync()
        {
            try
            {
                List<Phone> listaPhones = await _phoneService.GetAllAsync();

                if (listaPhones.Count == 0) return NotFound(RespuestaFactory.Fail("Error al obtener la lista de telefonos", 404));

                return Ok(RespuestaFactory.Ok("Telefonos consultados exitosamente", listaPhones));
            }
            catch (Exception ex) 
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar consultar los telefonos: {ex.Message}", 500));
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPhoneByIdAsync(int id)
        {
            try
            {
                Phone phone = await _phoneService.GetByIdAsync(id);

                if (phone == null) return NotFound(RespuestaFactory.Fail($"No se encontro el telefono con la ID: {id}", 404));

                return Ok(RespuestaFactory.Ok("Telefono encontrado", phone));
            }
            catch(Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar consultar el telefono: {ex.Message}", 500));
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreatePhoneAsync([FromBody] CreatePhoneDTO createPhone)
        {
            try
            {
                bool existsStudentId = await _phoneService.ExistsStudentIdAsync(createPhone.student_id);
                if (!existsStudentId) return NotFound(RespuestaFactory.Fail($"La ID: {createPhone.student_id} no corresponde a algun estudiante", 404));

                bool success = await _phoneService.AddAsync(createPhone);

                if (!success) return BadRequest(RespuestaFactory.Fail("Ocurrio un error al intentar crear el telefono", 400));

                return Ok(RespuestaFactory.Ok("Telefono creado exitosamente", createPhone));
            }
            catch (Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar crear el telefono: {ex.Message}", 500));
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePhoneAsync(int id, [FromBody] UpdatePhoneDTO updatePhone)
        {
            try
            {
                bool existById = await _phoneService.ExistsByIdAsync(id);
                if (!existById) return NotFound(RespuestaFactory.Fail($"La ID: {id} no corresponde a algun registro", 404));

                bool success = await _phoneService.UpdateAsync(id, updatePhone);

                if (!success) return BadRequest(RespuestaFactory.Fail("Ocurrio un error al intentar actualizar el telefono", 400));

                return Ok(RespuestaFactory.Ok("Telefono actualizado exitosamente", updatePhone));
            }
            catch (Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar actualizar el telefono: {ex.Message}", 500));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePhoneAsync(int id)
        {
            try
            {
                bool existById = await _phoneService.ExistsByIdAsync(id);
                if (!existById) return NotFound(RespuestaFactory.Fail($"La ID: {id} no corresponde a algun registro", 404));

                bool success = await _phoneService.DeleteAsync(id);

                if (!success) return BadRequest(RespuestaFactory.Fail($"Ocurrio un error al intentar borrar el telefono", 400));

                return Ok(RespuestaFactory.Ok("Telefono borrado exitosamente"));
            }
            catch(Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar borrar el telefono: {ex.Message}", 500));
            }
        }
    }
}
