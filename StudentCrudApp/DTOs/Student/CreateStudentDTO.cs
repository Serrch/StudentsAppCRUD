using System.ComponentModel.DataAnnotations;
using StudentCrudApp.Models.Enums;

namespace StudentCrudApp.DTOs.Student
{
    public class CreateStudentDTO
    {
        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(45, ErrorMessage = "El campo apellido no puede tener mas de 45 caracteres")]
        public string last_name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El segundo nombre es obligatorio.")]
        [StringLength(45, ErrorMessage = "El campo segundo nombre no puede tener mas de 45 caracteres")]
        public string? middle_name { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(45, ErrorMessage = "El campo nombre no puede tener mas de 45 caracteres")]
        public string first_name { get; set; } = string.Empty;

        public Gender? gender { get; set; }
    }
}
