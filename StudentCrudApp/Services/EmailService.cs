using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StudentCrudApp.Data;
using StudentCrudApp.DTOs.Email;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;

namespace StudentCrudApp.Services
{
    public class EmailService : IEmailService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public EmailService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<Email>> GetAllAsync()
        {
            return await _context.Emails.ToListAsync();
        }

        public async Task<Email?> GetByIdAsync(int id)
        {
            return await _context.Emails.FirstOrDefaultAsync(e => e.email_id == id);
        }

        public async Task<bool> AddAsync(CreateEmailDTO createEmail)
        {
            bool existsStudentId = await ExistsStudentIdAsync(createEmail.student_id);
            if (!existsStudentId) return false;

            var email = _mapper.Map<Email>(createEmail);
            await _context.Emails.AddAsync(email);

            int filasAfectadas = await _context.SaveChangesAsync();
            return filasAfectadas > 0;
        }

        public async Task<bool> UpdateAsync(int id, UpdateEmailDTO updateEmail)
        {
            bool existEmailId = await ExistsByIdAsync(id);
            if (!existEmailId) return false;

            var email = await _context.Emails.FindAsync(id);

            if (email == null) return false;

            _mapper.Map(updateEmail, email);

            email.updated_on = DateTime.Now;

            int filasAfectadas = await _context.SaveChangesAsync();

            return filasAfectadas > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var email = await GetByIdAsync(id);
            if(email == null) return false;

            _context.Emails.Remove(email);

            int filasAfectadas = await _context.SaveChangesAsync();

            return filasAfectadas > 0;
        }

        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _context.Emails.AnyAsync(e => e.email_id == id);
        }

        public async Task<bool> ExistsStudentIdAsync(int id)
        {
            bool existsIdStudent = await _context.Students.AnyAsync(s => s.student_id == id);
            
            return existsIdStudent;
        }
    }
}
