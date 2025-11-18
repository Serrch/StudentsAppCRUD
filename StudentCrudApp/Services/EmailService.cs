using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StudentCrudApp.Data;
using StudentCrudApp.DTOs.Email;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;
using StudentCrudApp.Utils;
using System.Numerics;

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

        public async Task<Respuesta<List<Email>>> GetAllAsync()
        {
            List<Email> emailList = await _context.Emails.ToListAsync();

            if (emailList.Count == 0) return RespuestaFactory.Fail<List<Email>>("No se han registrado emails", 404);

            return RespuestaFactory.Ok("Emails consultados con exito", emailList);
        }

        public async Task<Respuesta<Email>> GetByIdAsync(int id)
        {
            var email = await _context.Emails.FirstOrDefaultAsync(e => e.email_id == id);

            if (email == null) return RespuestaFactory.Fail<Email>($"No se encontro el telefono con la ID {id}", 404);

            return RespuestaFactory.Ok("Email consultado con exito", email);
        }

        public async Task<Respuesta<Email>> AddAsync(CreateEmailDTO createEmail)
        {
            bool existsStudentId = await ExistsStudentIdAsync(createEmail.student_id);
            if (!existsStudentId) return RespuestaFactory.Fail<Email>($"El ID: {createEmail.student_id} no corresponde a algun estudiante", 404);

            var email = _mapper.Map<Email>(createEmail);
            await _context.Emails.AddAsync(email);

            int filasAfectadas = await _context.SaveChangesAsync();
            if (filasAfectadas == 0) return RespuestaFactory.Fail<Email>("Ocurrio un error al crear el Email", 400);

            return RespuestaFactory.Ok("Email creado exitosamente", email);
        }

        public async Task<Respuesta<Email>> UpdateAsync(int id, UpdateEmailDTO updateEmail)
        {
            var email = await _context.Emails.FindAsync(id);

            if (email == null) return RespuestaFactory.Fail<Email>($"La ID: {id} no corresponde a algun email", 404);

            _mapper.Map(updateEmail, email);

            email.updated_on = DateTime.Now;

            int filasAfectadas = await _context.SaveChangesAsync();

            if (filasAfectadas == 0) return RespuestaFactory.Fail<Email>("Ocurrio un error al crear el email", 400);

            return RespuestaFactory.Ok("Email actualizado con exito", email);
        }


        public async Task<Respuesta<bool>> DeleteByIdAsync(int id)
        {
            var email = await _context.Emails.FindAsync(id);
            if(email == null) return RespuestaFactory.Fail<bool>($"La ID: {id} no corresponde a algun Email",404);

            _context.Emails.Remove(email);

            int filasAfectadas = await _context.SaveChangesAsync();

            if (filasAfectadas == 0) return RespuestaFactory.Fail<bool>("Ocurrió un error al eliminar el email", 400);

            return RespuestaFactory.Ok("Email eliminado con exito", true);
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
