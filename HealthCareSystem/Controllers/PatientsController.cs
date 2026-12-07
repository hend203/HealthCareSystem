using HealthCareSystem.Dtos.PatientDtos;
using HealthCareSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCareSystem.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class PatientsController(IPatientService service) : ApiControllerBase
    {
        // GET: api/patients?pageNumber=1&pageSize=10&searchTerm=Mona
        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10, string? searchTerm = null)
        {
            var result = await service.GetAllAsync(pageNumber, pageSize, searchTerm);
            return FromResult(result);
        }

        // GET: api/patients/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetByIdAsync(id);
            return FromResult(result);
        }

        // POST: api/patients
        [HttpPost]
        public async Task<IActionResult> Create(CreatePatientRequest request)
        {
            var result = await service.CreateAsync(request);
            return FromResult(result, StatusCodes.Status201Created);
        }

        // PUT: api/patients/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdatePatientRequest request)
        {
            if (id != request.Id)
                return BadRequest(Results.GenericResult<string>.Failure("Id in the route does not match the Id in the body."));

            var result = await service.UpdateAsync(request);
            return FromResult(result);
        }

        // DELETE: api/patients/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteAsync(id);
            return FromResult(result);
        }
    }
}
