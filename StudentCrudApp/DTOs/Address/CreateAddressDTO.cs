using System.ComponentModel.DataAnnotations;

namespace StudentCrudApp.DTOs.Address
{
    public class CreateAddressDTO
    {
        [Required(ErrorMessage = "El campo id de estudiante es obligatorio.")]
        public int student_id { get; set; }

        [Required(ErrorMessage = "El campo direccion es obligatorio")]
        [StringLength(100, ErrorMessage = "El campo direccion no debe tener mas de 100 caracteres")]
        public string? address_line { get; set; }

        [Required(ErrorMessage = "El campo ciudad es obligatorio")]
        [StringLength(45, ErrorMessage = "El campo ciudad no debe tener mas de 45 caracteres")]
        public string? city { get; set; }

        [Required(ErrorMessage = "El campo codigo postal es obligatorio")]
        [StringLength(45, ErrorMessage = "El campo codigo postal no debe tener mas de 45 caracteres")]
        [RegularExpression(@"^\d{5,11}$", ErrorMessage = "El teléfono debe contener solo números y tener entre 10 y 30 dígitos")]
        public string? zip_postcode { get; set; }

        [Required(ErrorMessage = "El campo estado es obligatorio")]
        [StringLength(45, ErrorMessage = "El campo estado no debe tener mas de 45 caracteres")]
        public string? state { get; set; }

    }
}
