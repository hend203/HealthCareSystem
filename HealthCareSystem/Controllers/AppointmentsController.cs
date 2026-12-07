using HealthCareSystem.Dtos.AppointmentDtos;
using HealthCareSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCareSystem.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentsController(IAppointmentService service) : ApiControllerBase
    {
        // GET: api/appointments?pageNumber=1&pageSize=10&searchTerm=Mona
        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10, string? searchTerm = null)
        {
            var result = await service.GetAllAsync(pageNumber, pageSize, searchTerm);
            return FromResult(result);
        }

        // GET: api/appointments/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetByIdAsync(id);
            return FromResult(result);
        }

        // GET: api/appointments/1/1/2026-11-02T10:00:00  (نفس الراوت القديم بالمفتاح المركّب)
        [HttpGet("{patientId:int}/{doctorId:int}/{appointmentDate:datetime}")]
        public async Task<IActionResult> GetByKey(int patientId, int doctorId, DateTime appointmentDate)
        {
            var result = await service.GetByKeyAsync(patientId, doctorId, appointmentDate);
            return FromResult(result);
        }

        // POST: api/appointments
        [HttpPost]
        public async Task<IActionResult> Create(CreateAppointmentRequest request)
        {
            var result = await service.CreateAsync(request);
            return FromResult(result, StatusCodes.Status201Created);
        }

        // PUT: api/appointments/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateAppointmentRequest request)
        {
            var result = await service.UpdateAsync(id, request);
            return FromResult(result);
        }

        // DELETE: api/appointments/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteAsync(id);
            return FromResult(result);
        }
    }
}
