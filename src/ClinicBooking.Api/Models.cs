namespace ClinicBooking.Api.Models;

public enum AppointmentStatus { Scheduled, Completed, Cancelled, NoShow }

public class Doctor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Specialisation { get; set; } = string.Empty;
}

public class Patient
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class Appointment
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime StartTime { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
}