using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using HealthCareSystem.Data;
using HealthCareSystem.Dtos.AppointmentDtos;
using HealthCareSystem.Entities;
using HealthCareSystem.Helper;
using HealthCareSystem.Repositories;
using HealthCareSystem.Results;
using HealthCareSystem.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HealthCareSystem.Tests;

public class AppointmentServiceTests
{
    private static IMapper CreateMapper()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAutoMapper(cfg => cfg.AddProfile<AppointmentProfile>());
        return services.BuildServiceProvider().GetRequiredService<IMapper>();
    }

    private static AppointmentService CreateService(HealthCareContext context)
        => new AppointmentService(
            new AppointmentRepository(context),
            new PatientRepository(context),
            new DoctorRepository(context),
            CreateMapper());

    private static async Task<(Patient patient, Doctor doctor)> SeedPatientAndDoctorAsync(HealthCareContext context)
    {
        var patient = new Patient { Name = "Mona Salah", DateOfBirth = new DateTime(1995, 5, 20) };
        var doctor = new Doctor { Name = "Dr. Yasser", Specialization = "Cardiology" };
        context.AddRange(patient, doctor);
        await context.SaveChangesAsync();
        return (patient, doctor);
    }

    [Fact]
    public async Task CreateAsync_CreatesAppointmentWithNamesFromNavigations()
    {
        using var context = TestDatabase.CreateContext();
        var (patient, doctor) = await SeedPatientAndDoctorAsync(context);
        var service = CreateService(context);

        var result = await service.CreateAsync(new CreateAppointmentRequest
        {
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            AppointmentDate = new DateTime(2026, 12, 20, 9, 30, 0)
        });

        Assert.True(result.IsSuccess);
        Assert.Equal("Mona Salah", result.Value.PatientName);
        Assert.Equal("Dr. Yasser", result.Value.DoctorName);
        Assert.Equal("Cardiology", result.Value.DoctorSpecialization);
    }

    [Fact]
    public async Task CreateAsync_RejectsDuplicateAppointment()
    {
        using var context = TestDatabase.CreateContext();
        var (patient, doctor) = await SeedPatientAndDoctorAsync(context);
        var service = CreateService(context);

        var request = new CreateAppointmentRequest
        {
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            AppointmentDate = new DateTime(2026, 12, 20, 9, 30, 0)
        };

        await service.CreateAsync(request);
        var second = await service.CreateAsync(request);

        Assert.True(second.IsFailure);
        Assert.Equal(Result.Conflict, second.ErrorCode);
        Assert.Equal(1, await context.Appointments.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_RejectsDoctorDoubleBooking()
    {
        using var context = TestDatabase.CreateContext();
        var (patient, doctor) = await SeedPatientAndDoctorAsync(context);

        var otherPatient = new Patient { Name = "Omar Khaled", DateOfBirth = new DateTime(1988, 11, 3) };
        context.Patients.Add(otherPatient);
        await context.SaveChangesAsync();

        var service = CreateService(context);
        var date = new DateTime(2026, 12, 21, 11, 0, 0);

        await service.CreateAsync(new CreateAppointmentRequest { PatientId = patient.Id, DoctorId = doctor.Id, AppointmentDate = date });
        var second = await service.CreateAsync(new CreateAppointmentRequest { PatientId = otherPatient.Id, DoctorId = doctor.Id, AppointmentDate = date });

        Assert.True(second.IsFailure);
        Assert.Equal(Result.Conflict, second.ErrorCode);
        Assert.Contains("already has an appointment", second.Error);
    }

    [Fact]
    public async Task CreateAsync_ReturnsNotFoundWhenPatientDoesNotExist()
    {
        using var context = TestDatabase.CreateContext();
        var (_, doctor) = await SeedPatientAndDoctorAsync(context);
        var service = CreateService(context);

        var result = await service.CreateAsync(new CreateAppointmentRequest
        {
            PatientId = 999,
            DoctorId = doctor.Id,
            AppointmentDate = new DateTime(2026, 12, 20, 9, 30, 0)
        });

        Assert.True(result.IsFailure);
        Assert.Equal(Result.NotFound, result.ErrorCode);
    }

    [Fact]
    public async Task UpdateAsync_MovesAppointmentToANewDate()
    {
        using var context = TestDatabase.CreateContext();
        var (patient, doctor) = await SeedPatientAndDoctorAsync(context);
        var service = CreateService(context);

        var created = await service.CreateAsync(new CreateAppointmentRequest
        {
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            AppointmentDate = new DateTime(2026, 12, 20, 9, 30, 0)
        });

        var newDate = new DateTime(2026, 12, 22, 14, 0, 0);
        var updated = await service.UpdateAsync(created.Value.Id, new UpdateAppointmentRequest { AppointmentDate = newDate });

        Assert.True(updated.IsSuccess);
        Assert.Equal(newDate, updated.Value.AppointmentDate);

        var stored = await context.Appointments.FirstAsync();
        Assert.Equal(newDate, stored.AppointmentDate);
    }

    [Fact]
    public void MappingProfiles_AreValid()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<PatientProfile>();
            cfg.AddProfile<DoctorProfile>();
            cfg.AddProfile<AppointmentProfile>();
        });

        var mapper = services.BuildServiceProvider().GetRequiredService<IMapper>();

        mapper.ConfigurationProvider.AssertConfigurationIsValid();
    }
}
