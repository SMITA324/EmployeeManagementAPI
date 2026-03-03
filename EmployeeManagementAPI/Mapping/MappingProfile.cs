using AutoMapper;
using EmployeeManagementAPI.Models;
using EmployeeManagementAPI.DTOs;

namespace EmployeeManagementAPI.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, EmployeeDto>();
            CreateMap<EmployeeDto, Employee>();
        }
    }
}