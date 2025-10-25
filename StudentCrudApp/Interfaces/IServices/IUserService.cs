using StudentCrudApp.DTOs.User;
using StudentCrudApp.Models;
using System.Security.Claims;

namespace StudentCrudApp.Interfaces.IServices
{
    public interface IUserService : IRepository<User>
    {
        Task<bool> AddAsync(RegisterUserDTO entity);

        Task<bool> UpdateAsync(int id, RegisterUserDTO entity);

        Task<string?> Login(LoginUserDTO entity);

        Task<bool> ExistsUserByEmail(LoginUserDTO loginUser);

        string CreateToken(User user);

        bool EqualPasswords(string pass1, string pass2);

        string HashPassword(User user);
    }
}
