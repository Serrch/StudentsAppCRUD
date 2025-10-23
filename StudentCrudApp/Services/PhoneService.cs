using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StudentCrudApp.Data;
using StudentCrudApp.DTOs.Phone;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;

namespace StudentCrudApp.Services
{
    public class PhoneService : IPhoneService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public PhoneService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<Phone>> GetAllAsync()
        {
            return await _context.Phones.ToListAsync();
        }

        public async Task<Phone?> GetByIdAsync(int id)
        {
            return await _context.Phones.FirstOrDefaultAsync(p => p.phone_id == id);
        }

        public async Task<bool> AddAsync(CreatePhoneDTO createPhone)
        {
            bool existsStudentId = await ExistsStudentIdAsync(createPhone.student_id);
            if (!existsStudentId) return false;

            var phone = _mapper.Map<Phone>(createPhone);
            await _context.Phones.AddAsync(phone);

            int filasAfectadas = await _context.SaveChangesAsync();
            return filasAfectadas > 0;
        }

        public async Task<bool> UpdateAsync(int id, UpdatePhoneDTO updatePhone)
        {
            bool existPhoneId = await ExistsByIdAsync(id);
            if(!existPhoneId) return false;

            var phone = await _context.Phones.FindAsync(id);

            if(phone == null) return false;

            _mapper.Map(updatePhone, phone);

            phone.updated_on = DateTime.Now;

            int filasAfectadas = await _context.SaveChangesAsync();

            return filasAfectadas > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var phone = await GetByIdAsync(id);
            if (phone == null) return false;

            _context.Phones.Remove(phone);

            int filasAfectadas = await _context.SaveChangesAsync();

            return filasAfectadas > 0;
        }

        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _context.Phones.AnyAsync(p => p.phone_id == id);
        }

        public async Task<bool> ExistsStudentIdAsync(int id)
        {
            bool existsIdStudent = await _context.Students.AnyAsync(s => s.student_id == id);

            return existsIdStudent;
        }

    }
}
