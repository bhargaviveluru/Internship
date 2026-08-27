using AutoMapper;

using EmployeeDirectory.Entities;
using EmployeeDirectory.Entities.DTO;
using EmployeeDirectory.Entities.Models;

namespace EmployeeDirectory.BLL.MappingProfiles
{
    public class EmployeeMappingProfile : Profile
    {
        public EmployeeMappingProfile()
        {
            CreateMap<UpdateEmployeeDto, Employee>();
        }
    }
}