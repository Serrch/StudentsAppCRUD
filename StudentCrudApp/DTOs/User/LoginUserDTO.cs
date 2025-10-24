using System.ComponentModel.DataAnnotations;

namespace StudentCrudApp.DTOs.User
{
    public class LoginUserDTO
    {
        [Required(ErrorMessage = "El campo email es obligatorio")]
        [StringLength(100, ErrorMessage = "El campo email no puede tener más de 100 caracteres")]
        [EmailAddress(ErrorMessage = "El campo email no tiene un formato válido")]
        public string email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo contraseña es obligatorio")]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
        public string password { get; set; } = string.Empty;
    }
}
