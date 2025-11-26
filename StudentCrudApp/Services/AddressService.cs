using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StudentCrudApp.Data;
using StudentCrudApp.DTOs.Address;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;
using StudentCrudApp.Utils;

namespace StudentCrudApp.Services
{
    public class AddressService : IAddressService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public AddressService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Respuesta<List<Address>>> GetAllAsync()
        {
            List<Address> addressesList = await _context.Addresses.ToListAsync();

            if (addressesList.Count == 0) return RespuestaFactory.Fail<List<Address>>("No se han registrado direcciones", 404);

            return RespuestaFactory.Ok("Direcciones consultadas con exito", addressesList);

        }

        public async Task<Respuesta<Address>> GetByIdAsync(int id)
        {
            var address = await _context.Addresses.FirstOrDefaultAsync(a => a.address_id == id);

            if (address == null) return RespuestaFactory.FailIdNotFound<Address>(id, "direccion");

            return RespuestaFactory.Ok("Direccion consultada con exito", address);
        }

        public async Task<Respuesta<Address>> AddAsync(CreateAddressDTO createAddress)
        {
            bool existsStudentId = await ExistsStudentIdAsync(createAddress.student_id);
            if (!existsStudentId) return RespuestaFactory.FailStudentNotFound<Address>(createAddress.student_id);

            var address = _mapper.Map<Address>(createAddress);
            await _context.Addresses.AddAsync(address);

            int filasAfectadas = await _context.SaveChangesAsync();
            if (filasAfectadas == 0) return RespuestaFactory.FailAction<Address>("crear", "direccion");

            return RespuestaFactory.Ok("Direccion creada exitosamente", address);   
        }

        public async Task<Respuesta<Address>> UpdateAsync(int id, UpdateAddressDTO updateAddress)
        {
            var address = await _context.Addresses.FindAsync(id);

            if (address == null) return RespuestaFactory.FailIdNotFound<Address>(id, "direccion");

            _mapper.Map(updateAddress, address);

            int filasAfectadas = await _context.SaveChangesAsync();

            if (filasAfectadas == 0) return RespuestaFactory.FailAction<Address>("actualizar", "direccion");

            return RespuestaFactory.Ok("Direccion actualizada con exito", address);
        }

        public async Task<Respuesta<bool>> DeleteByIdAsync(int id)
        {
            var address = await _context.Addresses.FindAsync(id);
            if (address == null) return RespuestaFactory.FailIdNotFound<bool>(id, "direccion");

            _context.Addresses.Remove(address);

            int filasAfectadas = await _context.SaveChangesAsync();

            if (filasAfectadas == 0) return RespuestaFactory.FailAction<bool>("borrar", "direccion");

            return RespuestaFactory.Ok("Direccion eliminada con exito", true);
        }

        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _context.Addresses.AnyAsync(a => a.address_id == id);
        }

        public async Task<bool> ExistsStudentIdAsync(int id)
        {
            bool existsIdStudent = await _context.Students.AnyAsync(s => s.student_id == id);

            return existsIdStudent;
        }
    }
}
