using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentCrudApp.DTOs.Student;
using StudentCrudApp.Interfaces.IServices;
using StudentCrudApp.Models;
using StudentCrudApp.Utils;

namespace StudentCrudApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetStudentsAsync()
        {
            try
            {
                List<Student> listaEstudiantes = await _studentService.GetAllAsync();

                if (listaEstudiantes.Count == 0) return NotFound(RespuestaFactory.Fail("Error al obtener la lista de estudiantes", 404));

                return Ok(RespuestaFactory.Ok("Estudiantes consultados exitosamente", listaEstudiantes));
            }
            catch (Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar consultar a los estudiantes: {ex.Message}", 500));
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            try
            {
                Student student = await _studentService.GetByIdAsync(id);

                if (student == null) return NotFound(RespuestaFactory.Fail($"No se encontro al estudiante con la ID: {id}", 404));

                return Ok(RespuestaFactory.Ok("Estudiante encontrado", student));
            }catch(Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar consultar al estudiante: {ex.Message}", 500));
            }
        }


        [HttpPost]
        public async Task<IActionResult> CreateStudentAsync([FromBody] CreateStudentDTO createStudent)
        {
            try
            {
                bool success = await _studentService.AddAsync(createStudent);

                if (!success) return BadRequest(RespuestaFactory.Fail("Ocurrio un error al crear al estudiante", 400));

                return Ok(RespuestaFactory.Ok("Estudiante creado exitosamente", createStudent));
            }catch(Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar crear al estudiante: {ex.Message}", 500));
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudentAsync(int id, [FromBody] CreateStudentDTO updateStudent)
        {
            try
            {
                bool existById = await _studentService.ExistsByIdAsync(id);
                if (!existById) return NotFound(RespuestaFactory.Fail("La ID de estudiante no corresponde a algun registro", 404));

                bool success = await _studentService.UpdateAsync(id, updateStudent);

                if (!success) return BadRequest(RespuestaFactory.Fail($"Ocurrio un error al intentar actualizar al estudiante {updateStudent.first_name}", 400));

                return Ok(RespuestaFactory.Ok("Estudiante actualizado exitosamente", updateStudent));
            }
            catch (Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar actualizar al estudiante: {ex.Message}", 500));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudentAsync(int id)
        {
            try
            {
                bool existById = await _studentService.ExistsByIdAsync(id);
                if (!existById) return NotFound(RespuestaFactory.Fail("La ID de estudiante no corresponde a algun registro", 404));

                bool success = await _studentService.DeleteAsync(id);

                if (!success) return BadRequest(RespuestaFactory.Fail($"Ocurrio un error al intentar borrar al estudiante", 400));

                return Ok(RespuestaFactory.Ok("Estudiante borrado exitosamente"));
            }catch(Exception ex)
            {
                return BadRequest(RespuestaFactory.Fail($"Ocurrio una excepcion al intentar borrar al estudiante: {ex.Message}", 500));
            }
        }
    }
}
