using StudentCrudApp.DTOs.Student;
using StudentCrudApp.Models;

namespace StudentCrudApp.Interfaces.IServices
{
    public interface IStudentService : IRepository<Student>
    {
        Task<bool> AddAsync(CreateStudentDTO entity);
        Task<bool> UpdateAsync(int id, CreateStudentDTO entity);
    }
}
