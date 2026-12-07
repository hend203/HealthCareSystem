namespace HealthCareSystem.Entities;

// Join entity with payload (AppointmentDate)
// بقى ليه Id خاص بيه (زي BaseEntity في مشروع DEPI) + Unique index على (PatientId, DoctorId, AppointmentDate)
// عشان نفس المريض يقدر يحجز مع نفس الدكتور في أيام مختلفة
public class Appointment : BaseEntity
{
    public int PatientId { get; set; }
    public virtual Patient Patient { get; set; } = null!;

    public int DoctorId { get; set; }
    public virtual Doctor Doctor { get; set; } = null!;

    public DateTime AppointmentDate { get; set; }
}
