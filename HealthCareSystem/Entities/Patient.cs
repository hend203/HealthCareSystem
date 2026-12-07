namespace HealthCareSystem.Entities;

public class Patient : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }

    // Many-to-Many: Patient <-> Doctor (من خلال Appointment)
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public virtual ICollection<Doctor> Doctors { get; set; } = new List<Doctor>(); // skip navigation
}
