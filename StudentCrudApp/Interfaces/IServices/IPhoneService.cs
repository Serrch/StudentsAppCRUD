using StudentCrudApp.DTOs.Phone;
using StudentCrudApp.Models;

namespace StudentCrudApp.Interfaces.IServices
{
    public interface IPhoneService : IRepository<Phone>
    {
        Task<bool> AddAsync(CreatePhoneDTO entity);
        Task<bool> UpdateAsync(int id, UpdatePhoneDTO entity);
        Task<bool> ExistsStudentIdAsync(int id);

    }
}
