using HealthCareSystem.Dtos.DoctorDtos;
using HealthCareSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCareSystem.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class DoctorsController(IDoctorService service) : ApiControllerBase
    {
        // GET: api/doctors?pageNumber=1&pageSize=10&searchTerm=Cardio
        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10, string? searchTerm = null)
        {
            var result = await service.GetAllAsync(pageNumber, pageSize, searchTerm);
            return FromResult(result);
        }

        // GET: api/doctors/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetByIdAsync(id);
            return FromResult(result);
        }

        // POST: api/doctors
        [HttpPost]
        public async Task<IActionResult> Create(CreateDoctorRequest request)
        {
            var result = await service.CreateAsync(request);
            return FromResult(result, StatusCodes.Status201Created);
        }

        // PUT: api/doctors/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateDoctorRequest request)
        {
            if (id != request.Id)
                return BadRequest(Results.GenericResult<string>.Failure("Id in the route does not match the Id in the body."));

            var result = await service.UpdateAsync(request);
            return FromResult(result);
        }

        // DELETE: api/doctors/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteAsync(id);
            return FromResult(result);
        }
    }
}
