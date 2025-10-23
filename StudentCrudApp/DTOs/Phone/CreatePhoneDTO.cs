using StudentCrudApp.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace StudentCrudApp.DTOs.Phone
{
    public class CreatePhoneDTO
    {
        [Required]
        public int student_id { get; set; }

        [Required(ErrorMessage = "El campo teléfono es obligatorio")]
        [StringLength(30, ErrorMessage = "El teléfono no puede tener más de 30 caracteres")]
        [RegularExpression(@"^\d{10,30}$", ErrorMessage = "El teléfono debe contener solo números y tener entre 10 y 30 dígitos")]
        public string phone { get; set; } = string.Empty;

        public PhoneType? phone_type { get; set; }

        [StringLength(5, ErrorMessage = "El campo codigo de país no puede tener más de 5 caracteres")]
        [RegularExpression(@"^\+?\d{1,5}$", ErrorMessage = "El codigo de país debe ser un número válido")]
        public string? country_code { get; set; } = "+";

        [StringLength(5, ErrorMessage = "El campo codigo de área no puede tener más de 5 caracteres")]
        [RegularExpression(@"^\d{1,5}$", ErrorMessage = "El codigo de área debe ser un número válido")]
        public string? area_code { get; set; }
    }
}
