using StudentCrudApp.DTOs.Address;
using StudentCrudApp.Models;

namespace StudentCrudApp.Interfaces.IServices
{
    public interface IAddressService : IRepository<Address>
    {
        Task<bool> AddAsync(CreateAddressDTO entity);
        Task<bool> UpdateAsync(int id, UpdateAddressDTO entity);
        Task<bool> ExistsStudentIdAsync(int id);
    }
}
