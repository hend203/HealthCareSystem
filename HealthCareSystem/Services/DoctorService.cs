using AutoMapper;
using HealthCareSystem.Dtos.DoctorDtos;
using HealthCareSystem.Entities;
using HealthCareSystem.Repositories;
using HealthCareSystem.Results;

namespace HealthCareSystem.Services
{
    public class DoctorService(IDoctorRepository repository, IMapper mapper) : IDoctorService
    {
        public async Task<GenericResult<PaginatedList<GetDoctorResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var list = await repository.GetAllAsync(pageNumber, pageSize, searchTerm);

            var response = new PaginatedList<GetDoctorResponse>
            {
                PageNumber = list.PageNumber,
                PageSize = list.PageSize,
                TotalRecords = list.TotalRecords,
                TotalPages = list.TotalPages,
                Data = mapper.Map<List<GetDoctorResponse>>(list.Data)
            };

            return GenericResult<PaginatedList<GetDoctorResponse>>.Success(response);
        }

        public async Task<GenericResult<GetDoctorResponse>> GetByIdAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
                return GenericResult<GetDoctorResponse>.Failure($"Doctor with Id = {id} is not found.", Result.NotFound);

            return GenericResult<GetDoctorResponse>.Success(mapper.Map<GetDoctorResponse>(entity));
        }

        public async Task<GenericResult<GetDoctorResponse>> CreateAsync(CreateDoctorRequest request)
        {
            var doctor = new Doctor
            {
                Name = request.Name.Trim(),
                Specialization = request.Specialization.Trim()
            };

            var created = await repository.CreateAsync(doctor);

            return GenericResult<GetDoctorResponse>.Success(mapper.Map<GetDoctorResponse>(created));
        }

        public async Task<GenericResult<GetDoctorResponse>> UpdateAsync(UpdateDoctorRequest request)
        {
            var entity = await repository.GetByIdAsync(request.Id);

            if (entity is null)
                return GenericResult<GetDoctorResponse>.Failure($"Doctor with Id = {request.Id} is not found.", Result.NotFound);

            entity.Name = request.Name.Trim();
            entity.Specialization = request.Specialization.Trim();

            var isUpdated = await repository.UpdateAsync(entity);

            if (!isUpdated)
                return GenericResult<GetDoctorResponse>.Failure("Failed to update the doctor.");

            return GenericResult<GetDoctorResponse>.Success(mapper.Map<GetDoctorResponse>(entity));
        }

        public async Task<GenericResult<bool>> DeleteAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
                return GenericResult<bool>.Failure($"Doctor with Id = {id} is not found.", Result.NotFound);

            if (await repository.HasAppointmentsAsync(id))
                return GenericResult<bool>.Failure("Cannot delete a doctor who has appointments.", Result.Conflict);

            var isDeleted = await repository.DeleteAsync(id);

            return isDeleted
                ? GenericResult<bool>.Success(true)
                : GenericResult<bool>.Failure("Failed to delete the doctor.");
        }
    }
}
