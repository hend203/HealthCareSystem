namespace HealthCareSystem.Entities;

public class Doctor : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;

    // Many-to-Many: Doctor <-> Patient (من خلال Appointment)
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public virtual ICollection<Patient> Patients { get; set; } = new List<Patient>(); // skip navigation
}
