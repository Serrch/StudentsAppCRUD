using StudentCrudApp.Models.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace StudentCrudApp.Models
{
    public class Phone
    {

        [Key]
        public int phone_id { get; set; }

        [ForeignKey("Student")]
        public int student_id { get; set; }

        [Required(ErrorMessage = "El campo teléfono es obligatorio")]
        [StringLength(30, ErrorMessage = "El teléfono no puede tener más de 30 caracteres")]
        [RegularExpression(@"^\d{10,30}$", ErrorMessage = "El teléfono debe contener solo números y tener entre 10 y 30 dígitos")]
        public string phone { get; set; } = string.Empty;

        public PhoneType? phone_type { get; set; }

        [StringLength(5, ErrorMessage = "El campo codigo de país no puede tener más de 5 caracteres")]
        [RegularExpression(@"^\+?\d{1,5}$", ErrorMessage = "El codigo de país debe ser un número válido")]
        public string? country_code { get; set; }

        [StringLength(5, ErrorMessage = "El campo codigo de área no puede tener más de 5 caracteres")]
        [RegularExpression(@"^\d{1,5}$", ErrorMessage = "El codigo de área debe ser un número válido")]
        public string? area_code { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime created_on { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        public DateTime updated_on { get; set; } = DateTime.Now;

        [JsonIgnore]
        public virtual Student Student { get; set; } = null!;
    }
}
