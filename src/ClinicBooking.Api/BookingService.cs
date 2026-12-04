using ClinicBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Api;

public record BookingResult(bool Success, Appointment? Appointment, string? Error);

public class BookingService(AppDbContext db)
{
    public async Task<BookingResult> BookAsync(int patientId, int doctorId, DateTime startTime)
    {
        if (startTime <= DateTime.Now)
            return Fail("Appointments must be in the future.");
        if (!await db.Patients.AnyAsync(p => p.Id == patientId))
            return Fail("Patient not found.");
        if (!await db.Doctors.AnyAsync(d => d.Id == doctorId))
            return Fail("Doctor not found.");
        if (await IsDoctorBookedAsync(doctorId, startTime))
            return Fail("This doctor is already booked at this time.");

        var appointment = new Appointment
        {
            PatientId = patientId,
            DoctorId = doctorId,
            StartTime = startTime
        };
        db.Appointments.Add(appointment);
        await db.SaveChangesAsync();
        return new BookingResult(true, appointment, null);
    }

    public async Task<BookingResult> RescheduleAsync(int appointmentId, DateTime newStartTime)
    {
        if (newStartTime <= DateTime.Now)
            return Fail("Appointments must be in the future.");

        var appointment = await db.Appointments
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.Status == AppointmentStatus.Scheduled);
        if (appointment is null)
            return Fail("Appointment not found or cannot be rescheduled.");
        if (await IsDoctorBookedAsync(appointment.DoctorId, newStartTime, appointmentId))
            return Fail("This doctor is already booked at this time.");

        appointment.StartTime = newStartTime;
        await db.SaveChangesAsync();
        return new BookingResult(true, appointment, null);
    }

    public async Task<BookingResult> CancelAsync(int appointmentId)
    {
        var appointment = await db.Appointments
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.Status == AppointmentStatus.Scheduled);
        if (appointment is null)
            return Fail("Appointment not found or already closed.");

        appointment.Status = AppointmentStatus.Cancelled;
        await db.SaveChangesAsync();
        return new BookingResult(true, appointment, null);
    }

    private Task<bool> IsDoctorBookedAsync(int doctorId, DateTime startTime, int excludeAppointmentId = 0) =>
        db.Appointments.AnyAsync(a =>
            a.DoctorId == doctorId &&
            a.StartTime == startTime &&
            a.Status == AppointmentStatus.Scheduled &&
            a.Id != excludeAppointmentId);

    private static BookingResult Fail(string error) => new(false, null, error);
}