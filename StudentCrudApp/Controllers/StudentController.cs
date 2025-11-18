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
            Respuesta<List<Student>> response = await _studentService.GetAllAsync();

            if (response.Status != 200) return NotFound(response);

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {

            Respuesta<Student> response = await _studentService.GetByIdAsync(id);

            if (response.Contenido == null) return NotFound(response);

            return Ok(response);
        }


        [HttpPost]
        public async Task<IActionResult> CreateStudentAsync([FromBody] CreateStudentDTO createStudent)
        {
            Respuesta<Student> response = await _studentService.AddAsync(createStudent);
            
            if (response.Status != 200) return BadRequest(response);
            
            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudentAsync(int id, [FromBody] CreateStudentDTO updateStudent)
        {
            Respuesta<Student> response = await _studentService.UpdateAsync(id, updateStudent);

            if (response.Status != 200) return BadRequest(response);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudentAsync(int id)
        {
            Respuesta<bool> response = await _studentService.DeleteByIdAsync(id);

            if (response.Status != 200) return BadRequest(response);

            return Ok(response);
        }
    }
}
