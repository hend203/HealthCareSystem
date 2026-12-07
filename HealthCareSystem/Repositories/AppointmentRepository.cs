using HealthCareSystem.Data;
using HealthCareSystem.Entities;
using HealthCareSystem.Results;
using Microsoft.EntityFrameworkCore;

namespace HealthCareSystem.Repositories
{
    public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(HealthCareContext dbContext) : base(dbContext)
        {
        }

        public async Task<PaginatedList<Appointment>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var query = _dbContext.Appointments
                                  .Include(a => a.Patient)
                                  .Include(a => a.Doctor)
                                  .AsNoTracking()
                                  .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(a => a.Patient.Name.Contains(term)
                                      || a.Doctor.Name.Contains(term)
                                      || a.Doctor.Specialization.Contains(term));
            }

            return await ToPaginatedListAsync(query.OrderBy(a => a.AppointmentDate), pageNumber, pageSize);
        }

        public async Task<Appointment?> GetByIdWithDetailsAsync(int id)
            => await _dbContext.Appointments
                               .Include(a => a.Patient)
                               .Include(a => a.Doctor)
                               .FirstOrDefaultAsync(a => a.Id == id);

        public async Task<Appointment?> GetByKeyAsync(int patientId, int doctorId, DateTime appointmentDate)
            => await _dbContext.Appointments
                               .Include(a => a.Patient)
                               .Include(a => a.Doctor)
                               .FirstOrDefaultAsync(a => a.PatientId == patientId
                                                      && a.DoctorId == doctorId
                                                      && a.AppointmentDate == appointmentDate);

        public async Task<bool> ExistsAsync(int patientId, int doctorId, DateTime appointmentDate, int? excludeId = null)
            => await _dbContext.Appointments.AnyAsync(a => a.PatientId == patientId
                                                        && a.DoctorId == doctorId
                                                        && a.AppointmentDate == appointmentDate
                                                        && (excludeId == null || a.Id != excludeId));

        public async Task<bool> DoctorIsBookedAsync(int doctorId, DateTime appointmentDate, int? excludeId = null)
            => await _dbContext.Appointments.AnyAsync(a => a.DoctorId == doctorId
                                                        && a.AppointmentDate == appointmentDate
                                                        && (excludeId == null || a.Id != excludeId));
    }
}
