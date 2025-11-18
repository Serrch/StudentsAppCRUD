using StudentCrudApp.DTOs.Email;
using StudentCrudApp.Models;

namespace StudentCrudApp.Interfaces.IServices
{
    public interface IEmailService : IRepository<Email>
    {
        Task<Respuesta<Email>> AddAsync(CreateEmailDTO entity);
        Task<Respuesta<Email>> UpdateAsync(int id, UpdateEmailDTO entity);
        Task<bool> ExistsStudentIdAsync(int id);
    }
}
