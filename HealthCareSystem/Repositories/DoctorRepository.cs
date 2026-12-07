using HealthCareSystem.Data;
using HealthCareSystem.Entities;
using HealthCareSystem.Results;
using Microsoft.EntityFrameworkCore;

namespace HealthCareSystem.Repositories
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(HealthCareContext dbContext) : base(dbContext)
        {
        }

        public async Task<PaginatedList<Doctor>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var query = _dbContext.Doctors.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(d => d.Name.Contains(term) || d.Specialization.Contains(term));
            }

            return await ToPaginatedListAsync(query.OrderBy(d => d.Name), pageNumber, pageSize);
        }

        public async Task<bool> HasAppointmentsAsync(int doctorId)
            => await _dbContext.Appointments.AnyAsync(a => a.DoctorId == doctorId);

        public async Task<bool> ExistsAsync(int doctorId)
            => await _dbContext.Doctors.AnyAsync(d => d.Id == doctorId);
    }
}
