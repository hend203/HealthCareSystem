using HealthCareSystem.Data;
using HealthCareSystem.Data.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace HealthCareSystem.Tests;

// قاعدة بيانات في الذاكرة (InMemory) لكل test عشان مفيش SQL Server وقت الاختبارات
public static class TestDatabase
{
    public static HealthCareContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<HealthCareContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .AddInterceptors(new SoftDeleteInterceptor(), new CreatedAtInterceptor(), new ModifiedAtInterceptor())
            .Options;

        return new HealthCareContext(options);
    }
}
