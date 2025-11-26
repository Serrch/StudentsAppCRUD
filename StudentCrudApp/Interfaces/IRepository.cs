using StudentCrudApp.Models;

namespace StudentCrudApp.Interfaces
{
    public interface IRepository<T>
    {
        Task <Respuesta<List<T>>> GetAllAsync();

        Task<Respuesta<T>> GetByIdAsync(int id);
        
        Task<Respuesta<bool>> DeleteByIdAsync(int id);
        Task<bool> ExistsByIdAsync(int id);
    }
}
