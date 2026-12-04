# Clinic Booking API (C#)

An ASP.NET Core minimal API for booking clinic appointments, using Entity Framework Core on SQL Server, with xUnit tests for the booking rules.

I built this to learn C# by porting the booking logic from my Python/Flask [Clinic Appointment & Analytics Platform](https://github.com/Nathan0646/clinic-appointment-platform).

## Tech stack
C# · ASP.NET Core (minimal APIs) · Entity Framework Core · SQL Server · xUnit

## Business rules
- A doctor cannot be double-booked at the same start time.
- Appointments must be in the future.
- Patient and doctor must exist.
- Rescheduling checks for conflicts, ignoring the appointment being moved.
- Cancelled slots can be booked again.

## Endpoints
| Method | Route | Purpose |
|---|---|---|
| GET | `/api/appointments` | List appointments |
| POST | `/api/appointments` | Book an appointment |
| PATCH | `/api/appointments/{id}/reschedule` | Move an appointment |
| PATCH | `/api/appointments/{id}/cancel` | Cancel an appointment |

Example request:
```json
POST /api/appointments
{ "patientId": 1, "doctorId": 1, "startTime": "2027-01-15T09:00:00" }
```
A conflicting booking returns `422` with `{ "error": "This doctor is already booked at this time." }`.

## Run it
1. Install the .NET 10 SDK and SQL Server (Express is fine).
2. Set your SQL Server instance in `src/ClinicBooking.Api/appsettings.json` (the default is `localhost\SQLEXPRESS`).
3. Create the database and seed two doctors and two patients:
   ```
   dotnet tool install --global dotnet-ef --version "10.*"
   dotnet ef database update --project src/ClinicBooking.Api
   ```
4. Start the API:
   ```
   dotnet run --project src/ClinicBooking.Api
   ```

## Tests
```
dotnet test
```
Seven xUnit tests cover booking, double-booking, missing doctors, past dates, rescheduling and cancellation.
The tests use EF Core's InMemory provider, so they check the business logic but not SQL Server constraints.

![Tests passing](docs/tests-passing.png)

## What I learned
[One or two sentences in your own words, for example: moving from Flask to C# taught me async/await, LINQ queries and dependency injection.]