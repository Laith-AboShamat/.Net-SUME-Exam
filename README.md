# University Management System API

A layered ASP.NET Core Web API that supports course management for administrators and enrollment for students. The solution targets .NET 8 and uses SQLite with Entity Framework Core.

## Prerequisites
- .NET SDK 8.0+

## Getting Started
1. Restore and build the solution:
   ```bash
   dotnet restore
   dotnet build
   ```
2. (Optional) Apply migrations manually if you prefer running the CLI:
   ```bash
   dotnet ef database update --project UMS.Infrastructure/UMS.Infrastructure.csproj --startup-project UMS.Api/UMS.Api.csproj
   ```
   The API automatically migrates and seeds on startup, so this step is optional.
3. Run the API:
   ```bash
   dotnet run --project UMS.Api/UMS.Api.csproj
   ```
4. The Swagger UI is available at `https://localhost:5001/swagger` (or the configured HTTPS port).

## Authentication
Basic authentication is simulated with hard-coded users.

| Username | Password | Role | Notes |
| -------- | -------- | ---- | ----- |
| admin | admin123 | Admin | Course/class management |
| S1001 | pass123 | Student | Computer Science |
| S1002 | pass123 | Student | Computer Science |
| S2001 | pass123 | Student | Software Engineering |

Include the header `Authorization: Basic base64(username:password)` for each request.

## API Endpoints

### Admin Portal
- **Create course class**: `POST /api/admin/course-classes`
  ```json
  {
    "courseName": "Introduction to Programming",
    "majorName": "Computer Science",
    "className": "CS101-C",
    "days": "Sunday, Tuesday, Thursday",
    "startTime": "10:00",
    "endTime": "11:30",
    "roomNumber": "Room 105",
    "capacity": 30
  }
  ```
  - Requires admin credentials.
  - Returns 201 Created on success.
  - Validation prevents conflicting schedules and invalid payloads.

### Student Portal
- **List available classes for authenticated student**: `GET /api/student/course-classes`
  - Uses the student's major to filter offerings.
  - Excludes classes that are full or already registered.
- **Register for a class**: `POST /api/student/enrollments`
  ```json
  {
    "courseClassId": "{class-guid}"
  }
  ```
  - Student number is inferred from the authenticated user.
  - Enforces capacity and schedule conflict rules.

## Project Structure
- UMS.Api – presentation layer, controllers, middleware, security.
- UMS.Application – business rules, DTOs, service abstractions.
- UMS.Infrastructure – EF Core persistence, repository implementation, migrations.
- UMS.Domain – domain entities.

More details are available in [docs/Architecture.md](docs/Architecture.md) and [docs/DatabaseDesign.md](docs/DatabaseDesign.md).
