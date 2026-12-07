using AutoMapper;
using HealthCareSystem.Dtos.AppointmentDtos;
using HealthCareSystem.Entities;

namespace HealthCareSystem.Helper
{
    public class AppointmentProfile : Profile
    {
        public AppointmentProfile()
        {
            CreateMap<Appointment, GetAppointmentResponse>()
                .ForMember(dest => dest.PatientName,
                    opt => opt.MapFrom(src => src.Patient.Name))
                .ForMember(dest => dest.DoctorName,
                    opt => opt.MapFrom(src => src.Doctor.Name))
                .ForMember(dest => dest.DoctorSpecialization,
                    opt => opt.MapFrom(src => src.Doctor.Specialization));
        }
    }
}
