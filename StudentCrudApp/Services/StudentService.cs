using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StudentCrudApp.Data;
using StudentCrudApp.DTOs.Student;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;
using StudentCrudApp.Utils;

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

        public async Task<Respuesta<List<Student>>> GetAllAsync()
        {
            List<Student> studentList =  await _context.Students
                .Include(s => s.Phones)
                .Include(s => s.Emails)
                .Include(s => s.Addresses)
                .ToListAsync();

            if (studentList.Count == 0) return RespuestaFactory.Fail<List<Student>>("No hay estudiantes", 404);

            return RespuestaFactory.Ok("Estudiantes consultados con exito", studentList);
        }

        public async Task<Respuesta<Student>> GetByIdAsync(int id)
        {
            var student = await _context.Students
                .Include(s => s.Phones)
                .Include(s => s.Emails)
                .Include(s => s.Addresses)
                .FirstOrDefaultAsync(s => s.student_id == id);
            
            if(student == null) return RespuestaFactory.Fail<Student>($"No se encontro al estudiante con la ID: {id}", 404);

            return RespuestaFactory.Ok("Estudiante consultado con exito", student);

        }

        public async Task<Respuesta<Student>> AddAsync(CreateStudentDTO createStudent)
        {
            var student = _mapper.Map<Student>(createStudent);
            await _context.Students.AddAsync(student);
            
            int filasAfectadas = await _context.SaveChangesAsync();
            
            if (filasAfectadas == 0)
                return RespuestaFactory.Fail<Student>("Ocurrió un error al crear al estudiante", 400);
            
            return RespuestaFactory.Ok("Estudiante creado exitosamente", student);
        }


        public async Task<Respuesta<Student>> UpdateAsync(int id, CreateStudentDTO updateStudent)
        {
            Student findStudent = await _context.Students.FindAsync(id);

            if (findStudent == null) return RespuestaFactory.Fail<Student>("No se encontro al estudiante", 404);

            _mapper.Map(updateStudent, findStudent);

            findStudent.updated_on = DateTime.Now;

            int filasAfectadas = await _context.SaveChangesAsync();

            if (filasAfectadas == 0) return RespuestaFactory.Fail<Student>("Ocurrio un error al actualizar al estudiante", 400);

            return RespuestaFactory.Ok("Estudiante actualizado correctamente", findStudent);

        }
        public async Task<Respuesta<bool>> DeleteByIdAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return RespuestaFactory.Fail<bool>($"No se encontró el estudiante con ID {id}",404);

            _context.Students.Remove(student);

            int filasAfectadas = await _context.SaveChangesAsync();

            if (filasAfectadas == 0)
                return RespuestaFactory.Fail<bool>("Ocurrió un error al eliminar el estudiante",400);

            return RespuestaFactory.Ok("Estudiante eliminado con éxito",true);
        }

        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _context.Students.AnyAsync(s => s.student_id == id);
        }
    }
}
