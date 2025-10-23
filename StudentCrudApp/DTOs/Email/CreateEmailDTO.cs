using StudentCrudApp.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace StudentCrudApp.DTOs.Email
{
    public class CreateEmailDTO
    {
        [Required(ErrorMessage = "El campo id de estudiante es obligatorio.")]
        public int student_id { get; set; }

        [Required(ErrorMessage = "El campo email es obligatorio.")]
        [StringLength(100, ErrorMessage = "El campo email no puede tener mas de 100 caracteres")]
        [EmailAddress(ErrorMessage = "El campo email no tiene un correo valido")]
        public string email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo tipo de email es obligatorio.")]
        public EmailType? email_type { get; set; }
    }
}
