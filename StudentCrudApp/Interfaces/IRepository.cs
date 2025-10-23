namespace StudentCrudApp.Interfaces
{
    public interface IRepository<T>
    {
        Task <List<T>> GetAllAsync();

        Task<T> GetByIdAsync(int id);
        
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsByIdAsync(int id);
    }
}
