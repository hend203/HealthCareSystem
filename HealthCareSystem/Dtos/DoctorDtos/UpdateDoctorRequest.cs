using System.ComponentModel.DataAnnotations;

namespace HealthCareSystem.Dtos.DoctorDtos
{
    public class UpdateDoctorRequest
    {
        [Required(ErrorMessage = "Id is required.")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialization is required.")]
        [MaxLength(100)]
        public string Specialization { get; set; } = string.Empty;
    }
}
