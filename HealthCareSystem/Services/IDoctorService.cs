using HealthCareSystem.Dtos.DoctorDtos;
using HealthCareSystem.Results;

namespace HealthCareSystem.Services
{
    public interface IDoctorService
    {
        Task<GenericResult<PaginatedList<GetDoctorResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<GenericResult<GetDoctorResponse>> GetByIdAsync(int id);
        Task<GenericResult<GetDoctorResponse>> CreateAsync(CreateDoctorRequest request);
        Task<GenericResult<GetDoctorResponse>> UpdateAsync(UpdateDoctorRequest request);
        Task<GenericResult<bool>> DeleteAsync(int id);
    }
}
