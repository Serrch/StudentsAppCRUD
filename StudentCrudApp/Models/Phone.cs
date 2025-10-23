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

        [Required]
        [StringLength(30, ErrorMessage ="El campo telefono no puede tener mas de 30 caracteres")]
        public string phone { get; set; } = string.Empty;

        public PhoneType? phone_type { get; set; }

        [StringLength(5, ErrorMessage = "El campo codigo de pais no puede tener mas de 5 caracteres")]
        public string? country_code { get; set; }

        [StringLength(5, ErrorMessage = "El campo codigo de area no puede tener mas de 5 caracteres")]
        public string? area_code { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime created_on { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        public DateTime updated_on { get; set; } = DateTime.Now;

        [JsonIgnore]
        public virtual Student Student { get; set; } = null!;
    }
}
