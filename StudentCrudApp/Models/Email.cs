
using StudentCrudApp.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace StudentCrudApp.Models
{
    public class Email
    {
        [Key]
        public int email_id { get; set; }

        [ForeignKey("Student")]
        public int student_id { get; set; }

        [Required(ErrorMessage ="El campo email es obligatorio")]
        [StringLength(100, ErrorMessage ="El campo email no puede tener mas de 100 caracteres")]
        [EmailAddress(ErrorMessage ="El campo email no tiene un correo valido")]
        public string email { get; set; } = string.Empty;

        public EmailType? email_type { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime created_on { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        public DateTime updated_on { get; set; } = DateTime.Now;

        [JsonIgnore] 
        public virtual Student Student { get; set; } = null!;
    }
}
