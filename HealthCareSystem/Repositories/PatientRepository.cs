using HealthCareSystem.Data;
using HealthCareSystem.Entities;
using HealthCareSystem.Results;
using Microsoft.EntityFrameworkCore;

namespace HealthCareSystem.Repositories
{
    public class PatientRepository : GenericRepository<Patient>, IPatientRepository
    {
        public PatientRepository(HealthCareContext dbContext) : base(dbContext)
        {
        }

        public async Task<PaginatedList<Patient>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var query = _dbContext.Patients.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(p => p.Name.Contains(term));
            }

            return await ToPaginatedListAsync(query.OrderBy(p => p.Name), pageNumber, pageSize);
        }

        public async Task<bool> HasAppointmentsAsync(int patientId)
            => await _dbContext.Appointments.AnyAsync(a => a.PatientId == patientId);

        public async Task<bool> ExistsAsync(int patientId)
            => await _dbContext.Patients.AnyAsync(p => p.Id == patientId);
    }
}
