using HealthCareSystem.Entities;
using HealthCareSystem.Results;

namespace HealthCareSystem.Repositories
{
    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
        Task<PaginatedList<Appointment>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<Appointment?> GetByIdWithDetailsAsync(int id);
        Task<Appointment?> GetByKeyAsync(int patientId, int doctorId, DateTime appointmentDate);
        Task<bool> ExistsAsync(int patientId, int doctorId, DateTime appointmentDate, int? excludeId = null);
        Task<bool> DoctorIsBookedAsync(int doctorId, DateTime appointmentDate, int? excludeId = null);
    }
}
