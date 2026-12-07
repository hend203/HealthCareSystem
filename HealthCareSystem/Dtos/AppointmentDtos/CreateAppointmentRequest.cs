using System.ComponentModel.DataAnnotations;

namespace HealthCareSystem.Dtos.AppointmentDtos
{
    public class CreateAppointmentRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "PatientId must be greater than 0.")]
        public int PatientId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "DoctorId must be greater than 0.")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Appointment date is required.")]
        public DateTime AppointmentDate { get; set; }
    }
}
