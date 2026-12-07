using System.Text.Json;
using HealthCareSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthCareSystem.Data
{
    public static class HealthCareContextSeeding
    {
        private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public static async Task SeedAsync(HealthCareContext dbContext)
        {
            await SeedPatientsAsync(dbContext);
            await SeedDoctorsAsync(dbContext);
            await SeedAppointmentsAsync(dbContext);
        }

        private static async Task SeedPatientsAsync(HealthCareContext dbContext)
        {
            if (await dbContext.Patients.AnyAsync())
                return;

            var patients = await ReadAsync<Patient>("Patients.json");
            if (patients.Count == 0)
                return;

            await dbContext.Patients.AddRangeAsync(patients);
            await dbContext.SaveChangesAsync();
        }

        private static async Task SeedDoctorsAsync(HealthCareContext dbContext)
        {
            if (await dbContext.Doctors.AnyAsync())
                return;

            var doctors = await ReadAsync<Doctor>("Doctors.json");
            if (doctors.Count == 0)
                return;

            await dbContext.Doctors.AddRangeAsync(doctors);
            await dbContext.SaveChangesAsync();
        }

        private static async Task SeedAppointmentsAsync(HealthCareContext dbContext)
        {
            if (await dbContext.Appointments.AnyAsync())
                return;

            var mona = await dbContext.Patients.FirstOrDefaultAsync(p => p.Name == "Mona Salah");
            var omar = await dbContext.Patients.FirstOrDefaultAsync(p => p.Name == "Omar Khaled");
            var yasser = await dbContext.Doctors.FirstOrDefaultAsync(d => d.Name == "Dr. Yasser");
            var laila = await dbContext.Doctors.FirstOrDefaultAsync(d => d.Name == "Dr. Laila");

            if (mona is null || omar is null || yasser is null || laila is null)
                return;

            await dbContext.Appointments.AddRangeAsync(
                new Appointment { PatientId = mona.Id, DoctorId = yasser.Id, AppointmentDate = new DateTime(2026, 11, 2, 10, 0, 0) },
                new Appointment { PatientId = mona.Id, DoctorId = laila.Id, AppointmentDate = new DateTime(2026, 11, 5, 12, 30, 0) },
                new Appointment { PatientId = omar.Id, DoctorId = yasser.Id, AppointmentDate = new DateTime(2026, 11, 2, 11, 0, 0) });

            await dbContext.SaveChangesAsync();
        }

        // بيقرأ الملف من مجلد الـ output (Data/Seeding) - مش path ثابت على جهاز معين
        private static async Task<List<T>> ReadAsync<T>(string fileName)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seeding", fileName);

            if (!File.Exists(path))
                return new List<T>();

            var json = await File.ReadAllTextAsync(path);

            return JsonSerializer.Deserialize<List<T>>(json, _jsonOptions) ?? new List<T>();
        }
    }
}
