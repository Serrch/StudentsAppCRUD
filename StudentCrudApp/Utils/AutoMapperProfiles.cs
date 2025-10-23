using AutoMapper;
using StudentCrudApp.DTOs;
using StudentCrudApp.DTOs.Student;
using StudentCrudApp.Models;
namespace StudentCrudApp.Utils
{
    public class AutoMapperProfiles: Profile
    {
        public AutoMapperProfiles() {
            CreateMap<CreateStudentDTO, Student>();
            CreateMap<UpdateStudentDto, Student>();
        
        }

    }
}
