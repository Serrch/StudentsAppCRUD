using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StudentCrudApp.Data;
using StudentCrudApp.DTOs.Student;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;

namespace StudentCrudApp.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public StudentService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _context.Students
                .Include(s => s.Phones)
                .Include(s => s.Emails)
                .Include(s => s.Addresses)
                .ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students
                .Include(s => s.Phones)
                .Include(s => s.Emails)
                .Include(s => s.Addresses)
                .FirstOrDefaultAsync(s => s.student_id == id);
        }

        public async Task<bool> AddAsync(CreateStudentDTO createStudent)
        {
            var student = _mapper.Map<Student>(createStudent);
            await _context.Students.AddAsync(student);

            int filasAfectadas = await _context.SaveChangesAsync();
            return filasAfectadas > 0;
        }

        public async Task<bool> UpdateAsync(int id, CreateStudentDTO updateStudent)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null) return false;

            _mapper.Map(updateStudent, student);

            student.updated_on = DateTime.Now;

            int filasAfectadas = await _context.SaveChangesAsync();

            return filasAfectadas > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var student = await GetByIdAsync(id);
            if (student == null) return false;

            _context.Students.Remove(student);

            int filasAfectadas = await _context.SaveChangesAsync();

            return filasAfectadas > 0;
        }

        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _context.Students.AnyAsync(s => s.student_id == id);
        }
    }
}
