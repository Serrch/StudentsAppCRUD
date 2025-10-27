using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StudentCrudApp.Data;
using StudentCrudApp.DTOs.Address;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;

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

        public async Task<List<Address>> GetAllAsync()
        {
            return await _context.Addresses.ToListAsync();
        }

        public async Task<Address?> GetByIdAsync(int id)
        {
            return await _context.Addresses.FirstOrDefaultAsync(a => a.address_id == id);
        }

        public async Task<bool> AddAsync(CreateAddressDTO createAddress)
        {
            bool existsStudentId = await ExistsStudentIdAsync(createAddress.student_id);
            if (!existsStudentId) return false;

            var address = _mapper.Map<Address>(createAddress);
            await _context.Addresses.AddAsync(address);

            int filasAfectadas = await _context.SaveChangesAsync();
            return filasAfectadas > 0;
        }

        public async Task<bool> UpdateAsync(int id, UpdateAddressDTO updateAddress)
        {
            bool existAddressId = await ExistsByIdAsync(id);
            if (!existAddressId) return false;

            var address = await _context.Addresses.FindAsync(id);

            if (address == null) return false;

            _mapper.Map(updateAddress, address);

            int filasAfectadas = await _context.SaveChangesAsync();

            return filasAfectadas > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var address = await GetByIdAsync(id);
            if (address == null) return false;

            _context.Addresses.Remove(address);

            int filasAfectadas = await _context.SaveChangesAsync();

            return filasAfectadas > 0;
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
