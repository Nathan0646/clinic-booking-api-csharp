using ClinicBooking.Api;
using ClinicBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Tests;

public class BookingServiceTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new AppDbContext(options);
        db.Doctors.Add(new Doctor { Id = 101, Name = "Dr. Test", Specialisation = "General Practice" });
        db.Patients.AddRange(
            new Patient { Id = 201, FullName = "Patient One", Email = "one@example.com" },
            new Patient { Id = 202, FullName = "Patient Two", Email = "two@example.com" });
        db.SaveChanges();
        return db;
    }

    private static DateTime Slot(int hour) => DateTime.Today.AddDays(1).AddHours(hour);

    [Fact]
    public async Task Book_Succeeds_WhenSlotIsFree()
    {
        using var db = CreateDb();
        var service = new BookingService(db);

        var result = await service.BookAsync(201, 101, Slot(9));

        Assert.True(result.Success);
        Assert.Equal(1, await db.Appointments.CountAsync());
    }

    [Fact]
    public async Task Book_Fails_WhenDoctorAlreadyBookedAtSameTime()
    {
        using var db = CreateDb();
        var service = new BookingService(db);
        await service.BookAsync(201, 101, Slot(9));

        var second = await service.BookAsync(202, 101, Slot(9));

        Assert.False(second.Success);
        Assert.Contains("already booked", second.Error);
    }

    [Fact]
    public async Task Book_Fails_WhenDoctorDoesNotExist()
    {
        using var db = CreateDb();
        var service = new BookingService(db);

        var result = await service.BookAsync(201, 999, Slot(9));

        Assert.False(result.Success);
        Assert.Equal("Doctor not found.", result.Error);
    }

    [Fact]
    public async Task Book_Fails_WhenTimeIsInThePast()
    {
        using var db = CreateDb();
        var service = new BookingService(db);

        var result = await service.BookAsync(201, 101, DateTime.Today.AddDays(-1));

        Assert.False(result.Success);
    }

    [Fact]
    public async Task Reschedule_Fails_WhenNewSlotIsTaken()
    {
        using var db = CreateDb();
        var service = new BookingService(db);
        await service.BookAsync(201, 101, Slot(9));
        var second = await service.BookAsync(202, 101, Slot(10));

        var result = await service.RescheduleAsync(second.Appointment!.Id, Slot(9));

        Assert.False(result.Success);
        Assert.Contains("already booked", result.Error);
    }

    [Fact]
    public async Task Reschedule_Succeeds_WhenNewSlotIsFree()
    {
        using var db = CreateDb();
        var service = new BookingService(db);
        var booked = await service.BookAsync(201, 101, Slot(9));

        var result = await service.RescheduleAsync(booked.Appointment!.Id, Slot(11));

        Assert.True(result.Success);
        Assert.Equal(Slot(11), result.Appointment!.StartTime);
    }

    [Fact]
    public async Task CancelledSlot_CanBeBookedAgain()
    {
        using var db = CreateDb();
        var service = new BookingService(db);
        var first = await service.BookAsync(201, 101, Slot(9));
        await service.CancelAsync(first.Appointment!.Id);

        var second = await service.BookAsync(202, 101, Slot(9));

        Assert.True(second.Success);
    }
}