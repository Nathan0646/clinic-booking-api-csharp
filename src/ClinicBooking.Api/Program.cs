using ClinicBooking.Api;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ClinicDb")));
builder.Services.AddScoped<BookingService>();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/api/appointments", async (AppDbContext db) =>
    await db.Appointments.OrderBy(a => a.StartTime).ToListAsync());

app.MapPost("/api/appointments", async (BookRequest request, BookingService service) =>
{
    var result = await service.BookAsync(request.PatientId, request.DoctorId, request.StartTime);
    return result.Success
        ? Results.Created($"/api/appointments/{result.Appointment!.Id}", result.Appointment)
        : Results.UnprocessableEntity(new { error = result.Error });
});

app.MapPatch("/api/appointments/{id:int}/reschedule", async (int id, RescheduleRequest request, BookingService service) =>
{
    var result = await service.RescheduleAsync(id, request.StartTime);
    return result.Success
        ? Results.Ok(result.Appointment)
        : Results.UnprocessableEntity(new { error = result.Error });
});

app.MapPatch("/api/appointments/{id:int}/cancel", async (int id, BookingService service) =>
{
    var result = await service.CancelAsync(id);
    return result.Success
        ? Results.Ok(result.Appointment)
        : Results.UnprocessableEntity(new { error = result.Error });
});

app.Run();

public record BookRequest(int PatientId, int DoctorId, DateTime StartTime);
public record RescheduleRequest(DateTime StartTime);