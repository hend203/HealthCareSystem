using System.ComponentModel.DataAnnotations;

namespace HealthCareSystem.Dtos.PatientDtos
{
    public class CreatePatientRequest
    {
        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required.")]
        public DateTime DateOfBirth { get; set; }
    }
}
