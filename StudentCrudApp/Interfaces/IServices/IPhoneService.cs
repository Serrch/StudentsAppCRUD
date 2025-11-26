using StudentCrudApp.DTOs.Phone;
using StudentCrudApp.Models;

namespace StudentCrudApp.Interfaces.IServices
{
    public interface IPhoneService : IRepository<Phone>
    {
        Task<Respuesta<Phone>> AddAsync(CreatePhoneDTO entity);
        Task<Respuesta<Phone>> UpdateAsync(int id, UpdatePhoneDTO entity);
        Task<bool> ExistsStudentIdAsync(int id);

    }
}
