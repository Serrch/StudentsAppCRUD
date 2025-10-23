
using System.ComponentModel.DataAnnotations;
using StudentCrudApp.Models.Enums;

namespace StudentCrudApp.Models
{
    public class Student
    {
        [Key]
        public int student_id { get; set; }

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

        [DataType(DataType.DateTime)]
        public DateTime created_on { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        public DateTime updated_on { get; set; } = DateTime.Now;

        public virtual ICollection<Phone> Phones { get; set; } = new List<Phone>();
        public virtual ICollection<Email> Emails { get; set; } = new List<Email>();
        public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
    }
}
