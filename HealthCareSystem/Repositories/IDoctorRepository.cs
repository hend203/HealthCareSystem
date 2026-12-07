using HealthCareSystem.Entities;
using HealthCareSystem.Results;

namespace HealthCareSystem.Repositories
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        Task<PaginatedList<Doctor>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<bool> HasAppointmentsAsync(int doctorId);
        Task<bool> ExistsAsync(int doctorId);
    }
}
