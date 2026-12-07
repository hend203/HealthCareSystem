using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using HealthCareSystem.Data;
using HealthCareSystem.Dtos.PatientDtos;
using HealthCareSystem.Entities;
using HealthCareSystem.Helper;
using HealthCareSystem.Repositories;
using HealthCareSystem.Results;
using HealthCareSystem.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthCareSystem.Tests;

public class PatientServiceTests
{
    // بنبني الـ mapper من نفس الـ DI extension اللي التطبيق بيستخدمه
    private static IMapper CreateMapper()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAutoMapper(cfg => cfg.AddProfile<PatientProfile>());
        return services.BuildServiceProvider().GetRequiredService<IMapper>();
    }

    private static PatientService CreateService(HealthCareContext context)
        => new PatientService(new PatientRepository(context), CreateMapper());

    [Fact]
    public async Task CreateAsync_AddsPatientAndReturnsMappedResponse()
    {
        using var context = TestDatabase.CreateContext();
        var service = CreateService(context);

        var result = await service.CreateAsync(new CreatePatientRequest
        {
            Name = "  Mona Salah  ",
            DateOfBirth = new DateTime(1995, 5, 20)
        });

        Assert.True(result.IsSuccess);
        Assert.Equal("Mona Salah", result.Value.Name);
        Assert.True(result.Value.Id > 0);
        Assert.NotNull(result.Value.CreatedAt); // CreatedAtInterceptor
        Assert.Equal(1, await context.Patients.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_RejectsDateOfBirthInTheFuture()
    {
        using var context = TestDatabase.CreateContext();
        var service = CreateService(context);

        var result = await service.CreateAsync(new CreatePatientRequest
        {
            Name = "Future Patient",
            DateOfBirth = DateTime.UtcNow.Date.AddDays(5)
        });

        Assert.True(result.IsFailure);
        Assert.Equal(Result.Validation, result.ErrorCode);
        Assert.Equal(0, await context.Patients.CountAsync());
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNotFoundCodeForMissingPatient()
    {
        using var context = TestDatabase.CreateContext();
        var service = CreateService(context);

        var result = await service.GetByIdAsync(999);

        Assert.True(result.IsFailure);
        Assert.Equal(Result.NotFound, result.ErrorCode);
        Assert.Contains("999", result.Error);
    }

    [Fact]
    public async Task GetAllAsync_PaginatesAndFiltersBySearchTerm()
    {
        using var context = TestDatabase.CreateContext();

        for (var i = 1; i <= 25; i++)
            context.Patients.Add(new Patient { Name = $"Patient {i:00}", DateOfBirth = new DateTime(1990, 1, 1) });

        context.Patients.Add(new Patient { Name = "Mona Salah", DateOfBirth = new DateTime(1995, 5, 20) });
        await context.SaveChangesAsync();

        var service = CreateService(context);

        var firstPage = await service.GetAllAsync(1, 10, null);
        Assert.True(firstPage.IsSuccess);
        Assert.Equal(10, firstPage.Value.Data!.Count());
        Assert.Equal(26, firstPage.Value.TotalRecords);
        Assert.Equal(3, firstPage.Value.TotalPages);

        var search = await service.GetAllAsync(1, 10, "Mona");
        Assert.Single(search.Value.Data!);
        Assert.Equal("Mona Salah", search.Value.Data!.First().Name);
    }

    [Fact]
    public async Task DeleteAsync_SoftDeletesAndHidesThePatient()
    {
        using var context = TestDatabase.CreateContext();
        var patient = new Patient { Name = "To Delete", DateOfBirth = new DateTime(1990, 1, 1) };
        context.Patients.Add(patient);
        await context.SaveChangesAsync();

        var service = CreateService(context);

        var result = await service.DeleteAsync(patient.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal(0, await context.Patients.CountAsync()); // الـ QueryFilter بيستبعد المحذوف
        Assert.Equal(1, await context.Patients.IgnoreQueryFilters().CountAsync());

        var deleted = await context.Patients.IgnoreQueryFilters().FirstAsync();
        Assert.True(deleted.IsDeleted);
        Assert.NotNull(deleted.ModifiedAt);
    }

    [Fact]
    public async Task DeleteAsync_RejectsPatientWhoHasAppointments()
    {
        using var context = TestDatabase.CreateContext();

        var patient = new Patient { Name = "Has Appointment", DateOfBirth = new DateTime(1990, 1, 1) };
        var doctor = new Doctor { Name = "Dr. Test", Specialization = "Test" };
        context.AddRange(patient, doctor);
        await context.SaveChangesAsync();

        context.Appointments.Add(new Appointment
        {
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            AppointmentDate = new DateTime(2026, 12, 1, 10, 0, 0)
        });
        await context.SaveChangesAsync();

        var service = CreateService(context);

        var result = await service.DeleteAsync(patient.Id);

        Assert.True(result.IsFailure);
        Assert.Equal(Result.Conflict, result.ErrorCode);
        Assert.Equal(1, await context.Patients.CountAsync());
    }
}
