using HealthCareSystem.Dtos.AppointmentDtos;
using HealthCareSystem.Results;

namespace HealthCareSystem.Services
{
    public interface IAppointmentService
    {
        Task<GenericResult<PaginatedList<GetAppointmentResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<GenericResult<GetAppointmentResponse>> GetByIdAsync(int id);
        Task<GenericResult<GetAppointmentResponse>> GetByKeyAsync(int patientId, int doctorId, DateTime appointmentDate);
        Task<GenericResult<GetAppointmentResponse>> CreateAsync(CreateAppointmentRequest request);
        Task<GenericResult<GetAppointmentResponse>> UpdateAsync(int id, UpdateAppointmentRequest request);
        Task<GenericResult<bool>> DeleteAsync(int id);
    }
}
