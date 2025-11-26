using StudentCrudApp.DTOs.Address;
using StudentCrudApp.Models;

namespace StudentCrudApp.Interfaces.IServices
{
    public interface IAddressService : IRepository<Address>
    {
        Task<Respuesta<Address>> AddAsync(CreateAddressDTO entity);
        Task<Respuesta<Address>> UpdateAsync(int id, UpdateAddressDTO entity);
        Task<bool> ExistsStudentIdAsync(int id);
    }
}
