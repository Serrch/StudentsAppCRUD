using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StudentCrudApp.Data;
using StudentCrudApp.DTOs.Phone;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;
using StudentCrudApp.Utils;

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

        public async Task<Respuesta<List<Phone>>> GetAllAsync()
        {
            List<Phone> phoneList = await _context.Phones.ToListAsync();
            
            if (phoneList.Count == 0) return RespuestaFactory.Fail<List<Phone>>("No se han registrado telefonos", 404);
            
            return RespuestaFactory.Ok("Telefonos consultados con exito", phoneList);
        }

        public async Task<Respuesta<Phone>> GetByIdAsync(int id)
        {
            var phone = await _context.Phones.FirstOrDefaultAsync(p => p.phone_id == id);

            if (phone == null) return RespuestaFactory.Fail<Phone>($"No se encontro el telefono con la ID {id}", 404);

            return RespuestaFactory.Ok("Telefono consultado con exito", phone);
        }

        public async Task<Respuesta<Phone>> AddAsync(CreatePhoneDTO createPhone)
        {
            bool existsStudentId = await ExistsStudentIdAsync(createPhone.student_id);
            if (!existsStudentId) return RespuestaFactory.Fail<Phone>($"El ID: {createPhone.student_id} no corresponde a algun estudiante", 404);

            var phone = _mapper.Map<Phone>(createPhone);
            await _context.Phones.AddAsync(phone);

            int filasAfectadas = await _context.SaveChangesAsync();
            if (filasAfectadas == 0) return RespuestaFactory.Fail<Phone>("Ocurrio un error al crear el telefono", 400);

            return RespuestaFactory.Ok("Telefono creado exitosamente", phone);

        }

        public async Task<Respuesta<Phone>> UpdateAsync(int id, UpdatePhoneDTO updatePhone)
        {
            var phone = await _context.Phones.FindAsync(id);

            if (phone == null) return RespuestaFactory.Fail<Phone>($"La ID: {id} no corresponde a algun telefono", 404);

            _mapper.Map(updatePhone, phone);

            phone.updated_on = DateTime.Now;

            int filasAfectadas = await _context.SaveChangesAsync();

            if (filasAfectadas == 0) return RespuestaFactory.Fail<Phone>("Ocurrio un error al actualizar el telefono", 400);

            return RespuestaFactory.Ok("Telefono actualizado con exito", phone);
        }

        public async Task<Respuesta<bool>> DeleteByIdAsync(int id)
        {
            var phone = await _context.Phones.FindAsync(id);

            if (phone == null)
                return RespuestaFactory.Fail<bool>($"La ID: {id} no corresponde a algun telefono", 404);

            _context.Phones.Remove(phone);

            int filasAfectadas = await _context.SaveChangesAsync();

            if (filasAfectadas == 0)
                return RespuestaFactory.Fail<bool>("Ocurrió un error al eliminar el telefono", 400);

            return RespuestaFactory.Ok("Telefono eliminado con exito", true);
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
