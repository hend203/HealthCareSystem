using AutoMapper;
using HealthCareSystem.Dtos.PatientDtos;
using HealthCareSystem.Entities;

namespace HealthCareSystem.Helper
{
    public class PatientProfile : Profile
    {
        public PatientProfile()
        {
            CreateMap<Patient, GetPatientResponse>();
        }
    }
}
