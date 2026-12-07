using HealthCareSystem.Entities;

namespace HealthCareSystem.Services
{
    public interface IJwtService
    {
        string GenerateToken(ApplicationUser user);
    }
}
