using System.ComponentModel.DataAnnotations;

namespace HealthCareSystem.Dtos.AppointmentDtos
{
    public class UpdateAppointmentRequest
    {
        [Required(ErrorMessage = "Appointment date is required.")]
        public DateTime AppointmentDate { get; set; }
    }
}
