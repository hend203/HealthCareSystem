using AutoMapper;
using HealthCareSystem.Dtos.DoctorDtos;
using HealthCareSystem.Entities;

namespace HealthCareSystem.Helper
{
    public class DoctorProfile : Profile
    {
        public DoctorProfile()
        {
            CreateMap<Doctor, GetDoctorResponse>();
        }
    }
}
