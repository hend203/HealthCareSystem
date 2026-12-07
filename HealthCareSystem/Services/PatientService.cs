using AutoMapper;
using HealthCareSystem.Dtos.PatientDtos;
using HealthCareSystem.Entities;
using HealthCareSystem.Repositories;
using HealthCareSystem.Results;

namespace HealthCareSystem.Services
{
    public class PatientService(IPatientRepository repository, IMapper mapper) : IPatientService
    {
        public async Task<GenericResult<PaginatedList<GetPatientResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var list = await repository.GetAllAsync(pageNumber, pageSize, searchTerm);

            var response = new PaginatedList<GetPatientResponse>
            {
                PageNumber = list.PageNumber,
                PageSize = list.PageSize,
                TotalRecords = list.TotalRecords,
                TotalPages = list.TotalPages,
                Data = mapper.Map<List<GetPatientResponse>>(list.Data)
            };

            return GenericResult<PaginatedList<GetPatientResponse>>.Success(response);
        }

        public async Task<GenericResult<GetPatientResponse>> GetByIdAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
                return GenericResult<GetPatientResponse>.Failure($"Patient with Id = {id} is not found.", Result.NotFound);

            return GenericResult<GetPatientResponse>.Success(mapper.Map<GetPatientResponse>(entity));
        }

        public async Task<GenericResult<GetPatientResponse>> CreateAsync(CreatePatientRequest request)
        {
            if (request.DateOfBirth.Date > DateTime.UtcNow.Date)
                return GenericResult<GetPatientResponse>.Failure("Date of birth cannot be in the future.");

            var patient = new Patient
            {
                Name = request.Name.Trim(),
                DateOfBirth = request.DateOfBirth.Date
            };

            var created = await repository.CreateAsync(patient);

            return GenericResult<GetPatientResponse>.Success(mapper.Map<GetPatientResponse>(created));
        }

        public async Task<GenericResult<GetPatientResponse>> UpdateAsync(UpdatePatientRequest request)
        {
            var entity = await repository.GetByIdAsync(request.Id);

            if (entity is null)
                return GenericResult<GetPatientResponse>.Failure($"Patient with Id = {request.Id} is not found.", Result.NotFound);

            if (request.DateOfBirth.Date > DateTime.UtcNow.Date)
                return GenericResult<GetPatientResponse>.Failure("Date of birth cannot be in the future.");

            entity.Name = request.Name.Trim();
            entity.DateOfBirth = request.DateOfBirth.Date;

            var isUpdated = await repository.UpdateAsync(entity);

            if (!isUpdated)
                return GenericResult<GetPatientResponse>.Failure("Failed to update the patient.");

            return GenericResult<GetPatientResponse>.Success(mapper.Map<GetPatientResponse>(entity));
        }

        public async Task<GenericResult<bool>> DeleteAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
                return GenericResult<bool>.Failure($"Patient with Id = {id} is not found.", Result.NotFound);

            if (await repository.HasAppointmentsAsync(id))
                return GenericResult<bool>.Failure("Cannot delete a patient who has appointments.", Result.Conflict);

            var isDeleted = await repository.DeleteAsync(id);

            return isDeleted
                ? GenericResult<bool>.Success(true)
                : GenericResult<bool>.Failure("Failed to delete the patient.");
        }
    }
}
