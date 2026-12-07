namespace HealthCareSystem.Dtos.DoctorDtos
{
    public class GetDoctorResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
    }
}
