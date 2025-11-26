using StudentCrudApp.DTOs.Student;
using StudentCrudApp.Models;

namespace StudentCrudApp.Interfaces.IServices
{
    public interface IStudentService : IRepository<Student>
    {
        Task<Respuesta<Student>> AddAsync(CreateStudentDTO entity);
        Task<Respuesta<Student>> UpdateAsync(int id, CreateStudentDTO entity);
    }
}
