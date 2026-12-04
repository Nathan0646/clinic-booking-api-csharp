using ClinicBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Api;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Doctor>().HasData(
            new Doctor { Id = 1, Name = "Dr. Alice Moyo", Specialisation = "General Practice" },
            new Doctor { Id = 2, Name = "Dr. Ben Naidoo", Specialisation = "Physiotherapy" });

        modelBuilder.Entity<Patient>().HasData(
            new Patient { Id = 1, FullName = "Test Patient One", Email = "one@example.com" },
            new Patient { Id = 2, FullName = "Test Patient Two", Email = "two@example.com" });

        modelBuilder.Entity<Appointment>().Property(a => a.Status).HasConversion<string>();
        modelBuilder.Entity<Appointment>().HasIndex(a => new { a.DoctorId, a.StartTime });
    }
}