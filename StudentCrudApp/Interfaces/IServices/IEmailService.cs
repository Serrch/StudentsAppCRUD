using StudentCrudApp.DTOs.Email;
using StudentCrudApp.Models;

namespace StudentCrudApp.Interfaces.IServices
{
    public interface IEmailService : IRepository<Email>
    {
        Task<bool> AddAsync(CreateEmailDTO entity);
        Task<bool> UpdateAsync(int id, UpdateEmailDTO entity);
        Task<bool> ExistsStudentIdAsync(int id);
    }
}
