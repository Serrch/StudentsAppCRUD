using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrudApp.DTOs.Address;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;
using StudentCrudApp.Utils;


namespace StudentCrudApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAdressAsync()
        {
            try
            {
                List<Address> listaAddress = await _addressService.GetAllAsync();

                if (listaAddress.Count == 0) return NotFound(RespuestaFactory.Fail("Error al obtener la lista de direcciones", 404));

                return Ok(RespuestaFactory.Ok("Direcciones consultadas exitosamente", listaAddress));
            }catch(Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar consultar las direcciones: {ex.Message}", 500));
            }

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAdressByIdAsync(int id)
        {
            try
            {
                Address address = await _addressService.GetByIdAsync(id);

                if (address == null) return NotFound(RespuestaFactory.Fail($"No se encontro la direccion con la ID: {id}", 404));
                return Ok(RespuestaFactory.Ok("Direccion encontrada", address));
            }
            catch(Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar consultar la direccion: {ex.Message}", 500));
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateAdressAsync([FromBody] CreateAddressDTO createAddress)
        {
            try
            {
                bool existsStudentId = await _addressService.ExistsStudentIdAsync(createAddress.student_id);
                if (!existsStudentId) return NotFound(RespuestaFactory.Fail($"La ID: {createAddress.student_id} no corresponde a algun estudiante", 404));

                bool success = await _addressService.AddAsync(createAddress);

                if (!success) return BadRequest(RespuestaFactory.Fail("Ocurrio un error al intentar crear la direccion", 400));

                return Ok(RespuestaFactory.Ok("Direccion creada exitosamente", createAddress));
            }
            catch (Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar crear la direccion: {ex.Message}", 500));
            }
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateAdressAsync(int id, [FromBody] UpdateAddressDTO updateAddress)
        {
            try
            {
                bool existById = await _addressService.ExistsByIdAsync(id);
                if (!existById) return NotFound(RespuestaFactory.Fail($"La ID: {id} no corresponde a algun registro", 404));

                bool success = await _addressService.UpdateAsync(id, updateAddress);

                if (!success) return BadRequest(RespuestaFactory.Fail("Ocurrio un error al intentar actualizar la direccion", 400));

                return Ok(RespuestaFactory.Ok("Direccion actualizada exitosamente", updateAddress));
            }
            catch (Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar actualizar la direccion: {ex.Message}", 500));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdressAsync(int id)
        {
            try
            {
                bool existById = await _addressService.ExistsByIdAsync(id);
                if (!existById) return NotFound(RespuestaFactory.Fail($"La ID: {id} no corresponde a algun registro", 404));

                bool success = await _addressService.DeleteAsync(id);

                if (!success) return BadRequest(RespuestaFactory.Fail($"Ocurrio un error al intentar borrar la direccion", 400));

                return Ok(RespuestaFactory.Ok("Dirrecion borrada exitosamente"));
            }
            catch (Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar borrar la direccion: {ex.Message}", 500));
            }
        }

    }
}
