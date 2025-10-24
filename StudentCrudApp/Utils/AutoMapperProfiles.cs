using AutoMapper;
using StudentCrudApp.DTOs.Address;
using StudentCrudApp.DTOs.Email;
using StudentCrudApp.DTOs.Phone;
using StudentCrudApp.DTOs.Student;
using StudentCrudApp.DTOs.User;
using StudentCrudApp.Models;
namespace StudentCrudApp.Utils
{
    public class AutoMapperProfiles: Profile
    {
        public AutoMapperProfiles() {
            CreateMap<CreateStudentDTO, Student>();
            CreateMap<UpdateStudentDto, Student>();

            CreateMap<CreateEmailDTO, Email>();
            CreateMap<UpdateEmailDTO, Email>();

            CreateMap<CreatePhoneDTO, Phone>();
            CreateMap<UpdatePhoneDTO, Phone>();

            CreateMap<CreateAddressDTO,  Address>();
            CreateMap<UpdateAddressDTO, Address>();

            CreateMap<LoginUserDTO, User>();
            CreateMap<RegisterUserDTO, User>()
            .ForMember(dest => dest.password, opt => opt.MapFrom(src => src.password));



        }

    }
}
