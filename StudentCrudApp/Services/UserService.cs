using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentCrudApp.Data;
using StudentCrudApp.DTOs.User;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;
using StudentCrudApp.Utils;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentCrudApp.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public UserService(AppDbContext context, IConfiguration configuration, IMapper mapper)
        {
            _context = context;
            _configuration = configuration;
            _mapper = mapper;
        }

        public async Task<Respuesta<List<User>>> GetAllAsync()
        {
            List<User> userList = await _context.Users.ToListAsync();

            if (userList.Count == 0) return RespuestaFactory.Fail<List<User>>("Lista de usuarios vacia", 404);

            return RespuestaFactory.Ok("Usuarios consultados con exito", userList);
        }

        public async Task<Respuesta<User>> GetByIdAsync(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.user_id == id);

            if (user == null) return RespuestaFactory.Fail<User>($"No se encontro al usuario con la ID: {id}", 404);

            return RespuestaFactory.Ok("Usuario consultado con exito", user);
        }

        public async Task<bool> AddAsync(RegisterUserDTO registerUser)
        {
            bool existEmail = await _context.Users.AnyAsync(u => u.email == registerUser.email);
            if (existEmail) return false;

            bool equalPassword = EqualPasswords(registerUser.password, registerUser.confirm_password);
            if (!equalPassword) return false;

            var user = _mapper.Map<User>(registerUser);
            user.password = HashPassword(user);

            await _context.Users.AddAsync(user);

            int filasAfecadas = await _context.SaveChangesAsync();
            return filasAfecadas > 0;
        }

        public async Task<bool> UpdateAsync(int id, RegisterUserDTO updateUser)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            bool existEmail = await _context.Users.AnyAsync(u => u.email == updateUser.email && u.user_id != id);
            if (existEmail) return false;

            bool equalPassword = EqualPasswords(updateUser.password, updateUser.confirm_password);
            if (!equalPassword) return false;

            _mapper.Map(updateUser, user);

            user.password = HashPassword(user);
            user.updated_on = DateTime.Now;

            int filasAfectadas = await _context.SaveChangesAsync();

            return filasAfectadas > 0;
        }

        public async Task<Respuesta<bool>> DeleteByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return RespuestaFactory.Fail<bool>($"La ID: {id} no corresponde a algun usuario", 404);

            _context.Users.Remove(user);

            int filasAfectadas = await _context.SaveChangesAsync();

            if (filasAfectadas == 0) return RespuestaFactory.Fail<bool>("Ocurrio un error al intentar borrar al usuario", 400);

            return RespuestaFactory.Ok("Usuario borrado con exito", true);
        }

        public async Task<string?> Login(LoginUserDTO loginUser)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.email == loginUser.email);
            if (user == null) return null;

            var result = _passwordHasher.VerifyHashedPassword(user, user.password, loginUser.password);
            if (result == PasswordVerificationResult.Failed)
                return null;

            var token = CreateToken(user);

            return token;
        }

        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _context.Users.AnyAsync(u => u.user_id == id);
        }

        public string CreateToken(User user)
        {
            var jwt = _configuration.GetSection("Jwt").Get<Jwt>();

            var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, jwt.Subject),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Iat,new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(),ClaimValueTypes.Integer64),
                    new Claim("user_id", user.user_id.ToString()),
                    new Claim("email", user.email)
                };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
            var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                jwt.Issuer,
                jwt.Audience,
                claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: signIn
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<bool> ExistsUserByEmail(LoginUserDTO loginUser)
        {
            bool existByEmail = await _context.Users.AnyAsync(u => u.email == loginUser.email);
            if (!existByEmail) return false;
            return true;
        }

        public bool EqualPasswords(string pass1, string pass2)
        {
            return pass1 == pass2;
        }

        public string HashPassword(User user)
        {
            string hashPass = _passwordHasher.HashPassword(user, user.password);
            return hashPass;
        }

    }
}
