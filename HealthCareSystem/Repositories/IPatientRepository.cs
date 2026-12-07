using HealthCareSystem.Entities;
using HealthCareSystem.Results;

namespace HealthCareSystem.Repositories
{
    public interface IPatientRepository : IGenericRepository<Patient>
    {
        Task<PaginatedList<Patient>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<bool> HasAppointmentsAsync(int patientId);
        Task<bool> ExistsAsync(int patientId);
    }
}
