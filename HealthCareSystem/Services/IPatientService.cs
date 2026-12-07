using HealthCareSystem.Dtos.PatientDtos;
using HealthCareSystem.Results;

namespace HealthCareSystem.Services
{
    public interface IPatientService
    {
        Task<GenericResult<PaginatedList<GetPatientResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<GenericResult<GetPatientResponse>> GetByIdAsync(int id);
        Task<GenericResult<GetPatientResponse>> CreateAsync(CreatePatientRequest request);
        Task<GenericResult<GetPatientResponse>> UpdateAsync(UpdatePatientRequest request);
        Task<GenericResult<bool>> DeleteAsync(int id);
    }
}
