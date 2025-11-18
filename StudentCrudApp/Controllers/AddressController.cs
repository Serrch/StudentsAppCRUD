using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrudApp.DTOs.Address;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;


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
            Respuesta<List<Address>> response = await _addressService.GetAllAsync();

            if (response.Status != 200) return NotFound(response);

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAdressByIdAsync(int id)
        {
            Respuesta<Address> response = await _addressService.GetByIdAsync(id);

            if (response.Contenido == null) return NotFound(response);

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAdressAsync([FromBody] CreateAddressDTO createAddress)
        {
            Respuesta<Address> response = await _addressService.AddAsync(createAddress);

            if (response.Status != 200) return BadRequest(response);

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAdressAsync(int id, [FromBody] UpdateAddressDTO updateAddress)
        {
            Respuesta<Address> response = await _addressService.UpdateAsync(id, updateAddress);

            if (response.Status != 200) return BadRequest(response);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdressAsync(int id)
        {
            Respuesta<bool> response = await _addressService.DeleteByIdAsync(id);

            if (response.Status != 200) return BadRequest(response);

            return Ok(response);
        }

    }
}
