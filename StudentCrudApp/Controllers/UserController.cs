using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrudApp.DTOs.User;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;
using StudentCrudApp.Utils;

namespace StudentCrudApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserDTO loginUser)
        {
            try
            {
                bool ExistByEmail = await _userService.ExistsUserByEmail(loginUser);
                if (!ExistByEmail) return BadRequest(RespuestaFactory.Fail($"El usuario con el email: {loginUser.email} no existe", 400));

                string token = await _userService.Login(loginUser);

                if (token == null) return BadRequest(RespuestaFactory.Fail("Ocurrio un error al iniciar sesion", 400));

                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,       
                    Secure = true,         
                    SameSite = SameSiteMode.None,  
                };

                Response.Cookies.Append("jwt", token, cookieOptions);

                return Ok(RespuestaFactory.Ok("Sesión iniciada correctamente"));
            }
            catch (Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar hacer login: {ex.Message}", 500));
            }
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            try
            {
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None
                };

                Response.Cookies.Delete("jwt", cookieOptions);

                return Ok(RespuestaFactory.Ok("Sesión cerrada correctamente"));
            }
            catch (Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio un error al intentar cerrar la sesion: {ex.Message}", 500));
            }
        }


        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUsersAsync()
        {
            try
            {
                List<User> listUsers = await _userService.GetAllAsync();

                if (listUsers.Count == 0) return NotFound(RespuestaFactory.Fail("Error al obtener la lista de Usuarios", 404));

                return Ok(RespuestaFactory.Ok("Usuarios consultados exitosamente", listUsers));
            }catch(Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar consultar a los usuarios: {ex.Message}", 500));
            }
        }


        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetUserByIdAsync(int id)
        {
            try
            {
                User user = await _userService.GetByIdAsync(id);

                if (user == null) return NotFound(RespuestaFactory.Fail($"No se encontro al usuario con la ID: {id}", 404));
                return Ok(RespuestaFactory.Ok("Usuario encontrado", user));
            }catch(Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar consultar al usuario: {ex.Message}", 500));
            }
        }


        [HttpPost]
        public async Task<IActionResult> CreateUserAsync([FromBody] RegisterUserDTO createUser)
        {
            try
            {
                bool equalPass = _userService.EqualPasswords(createUser.password, createUser.confirm_password);
                if (!equalPass) return BadRequest(RespuestaFactory.Fail("Las contrasenas son diferentes", 400));

                bool success = await _userService.AddAsync(createUser);

                if (!success) return BadRequest(RespuestaFactory.Fail("Ocurrio un error al intentar crear al usuario", 400));

                return Ok(RespuestaFactory.Ok("Usuario creado exitosamente", createUser));

            }
            catch(Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar crear al usuario: {ex.Message}", 500));
            }
        }


        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateUserAsync(int id, [FromBody] RegisterUserDTO updateUser)
        {
            try { 
                bool existById = await _userService.ExistsByIdAsync(id);
                if (!existById) return NotFound(RespuestaFactory.Fail($"La ID: {id} no corresponde a algun registro", 404));

                bool success = await _userService.UpdateAsync(id, updateUser);

                if(!success) return BadRequest(RespuestaFactory.Fail($"Ocurrio un error al intentar actualizar al usuario", 400));

                return Ok(RespuestaFactory.Ok("Usuario actualizado exitosamente", updateUser));

            }catch(Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar actualizar al usuario: {ex.Message}", 500));
            }
        }
        

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteUserAsync(int id)
        {
            try
            {
                bool existById = await _userService.ExistsByIdAsync(id);
                if (!existById) return NotFound(RespuestaFactory.Fail($"La ID: {id} no corresponde a algun registro", 404));

                bool success = await _userService.DeleteAsync(id);
                if (!success) return BadRequest(RespuestaFactory.Fail($"Ocurrio un error al intentar borrar al usuario", 400));

                return Ok(RespuestaFactory.Ok("Usuario borrado exitosamente"));
            }
            catch (Exception ex) {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar borrar al usuario: {ex.Message}", 500));
            }
        }


    }
}
