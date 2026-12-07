using AutoMapper;
using HealthCareSystem.Dtos.AppointmentDtos;
using HealthCareSystem.Entities;
using HealthCareSystem.Repositories;
using HealthCareSystem.Results;

namespace HealthCareSystem.Services
{
    public class AppointmentService(
        IAppointmentRepository repository,
        IPatientRepository patientRepository,
        IDoctorRepository doctorRepository,
        IMapper mapper) : IAppointmentService
    {
        public async Task<GenericResult<PaginatedList<GetAppointmentResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var list = await repository.GetAllAsync(pageNumber, pageSize, searchTerm);

            var response = new PaginatedList<GetAppointmentResponse>
            {
                PageNumber = list.PageNumber,
                PageSize = list.PageSize,
                TotalRecords = list.TotalRecords,
                TotalPages = list.TotalPages,
                Data = mapper.Map<List<GetAppointmentResponse>>(list.Data)
            };

            return GenericResult<PaginatedList<GetAppointmentResponse>>.Success(response);
        }

        public async Task<GenericResult<GetAppointmentResponse>> GetByIdAsync(int id)
        {
            var entity = await repository.GetByIdWithDetailsAsync(id);

            if (entity is null)
                return GenericResult<GetAppointmentResponse>.Failure($"Appointment with Id = {id} is not found.", Result.NotFound);

            return GenericResult<GetAppointmentResponse>.Success(mapper.Map<GetAppointmentResponse>(entity));
        }

        public async Task<GenericResult<GetAppointmentResponse>> GetByKeyAsync(int patientId, int doctorId, DateTime appointmentDate)
        {
            var entity = await repository.GetByKeyAsync(patientId, doctorId, appointmentDate);

            if (entity is null)
                return GenericResult<GetAppointmentResponse>.Failure(
                    $"Appointment for patient {patientId} with doctor {doctorId} on {appointmentDate:yyyy-MM-dd HH:mm} is not found.",
                    Result.NotFound);

            return GenericResult<GetAppointmentResponse>.Success(mapper.Map<GetAppointmentResponse>(entity));
        }

        public async Task<GenericResult<GetAppointmentResponse>> CreateAsync(CreateAppointmentRequest request)
        {
            if (!await patientRepository.ExistsAsync(request.PatientId))
                return GenericResult<GetAppointmentResponse>.Failure($"Patient with Id = {request.PatientId} is not found.", Result.NotFound);

            if (!await doctorRepository.ExistsAsync(request.DoctorId))
                return GenericResult<GetAppointmentResponse>.Failure($"Doctor with Id = {request.DoctorId} is not found.", Result.NotFound);

            if (await repository.ExistsAsync(request.PatientId, request.DoctorId, request.AppointmentDate))
                return GenericResult<GetAppointmentResponse>.Failure("This appointment already exists.", Result.Conflict);

            if (await repository.DoctorIsBookedAsync(request.DoctorId, request.AppointmentDate))
                return GenericResult<GetAppointmentResponse>.Failure("This doctor already has an appointment at this time.", Result.Conflict);

            var appointment = new Appointment
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                AppointmentDate = request.AppointmentDate
            };

            var created = await repository.CreateAsync(appointment);
            var withDetails = await repository.GetByIdWithDetailsAsync(created.Id);

            return GenericResult<GetAppointmentResponse>.Success(mapper.Map<GetAppointmentResponse>(withDetails ?? created));
        }

        public async Task<GenericResult<GetAppointmentResponse>> UpdateAsync(int id, UpdateAppointmentRequest request)
        {
            var entity = await repository.GetByIdWithDetailsAsync(id);

            if (entity is null)
                return GenericResult<GetAppointmentResponse>.Failure($"Appointment with Id = {id} is not found.", Result.NotFound);

            if (await repository.ExistsAsync(entity.PatientId, entity.DoctorId, request.AppointmentDate, excludeId: id))
                return GenericResult<GetAppointmentResponse>.Failure("An appointment with the new date already exists.", Result.Conflict);

            if (await repository.DoctorIsBookedAsync(entity.DoctorId, request.AppointmentDate, excludeId: id))
                return GenericResult<GetAppointmentResponse>.Failure("This doctor already has an appointment at this time.", Result.Conflict);

            entity.AppointmentDate = request.AppointmentDate;

            var isUpdated = await repository.UpdateAsync(entity);

            if (!isUpdated)
                return GenericResult<GetAppointmentResponse>.Failure("Failed to update the appointment.");

            return GenericResult<GetAppointmentResponse>.Success(mapper.Map<GetAppointmentResponse>(entity));
        }

        public async Task<GenericResult<bool>> DeleteAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
                return GenericResult<bool>.Failure($"Appointment with Id = {id} is not found.", Result.NotFound);

            var isDeleted = await repository.DeleteAsync(id);

            return isDeleted
                ? GenericResult<bool>.Success(true)
                : GenericResult<bool>.Failure("Failed to delete the appointment.");
        }
    }
}
