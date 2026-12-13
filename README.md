# Student Result Portal

Student Result Portal is a full-stack application for managing students,
subjects, and exam marks, and viewing student report cards. The Angular
frontend communicates with an ASP.NET Core REST API backed by PostgreSQL.

## Features

- View and filter students by class; create and update student records.
- View, create, and update subjects.
- Create and update marks for a student, subject, and exam term.
- Generate a report card with marks and summary information.
- Check the API's PostgreSQL connection.

## Technology

- **Frontend:** Angular 21, TypeScript, RxJS
- **Backend:** ASP.NET Core on .NET 10, Entity Framework Core
- **Database:** PostgreSQL with the Npgsql EF Core provider
- **API documentation:** OpenAPI and Swagger UI in Development

## Prerequisites

- .NET 10 SDK
- Node.js compatible with Angular 21 and npm 11.21.3
- A reachable PostgreSQL database with the application's tables and schema

The backend does not create or seed the database automatically. No EF Core
migrations are included, so provision the PostgreSQL schema before using
database-backed endpoints.

## Configuration

The API requires the `ConnectionStrings:DefaultConnection` setting. For local
development, store it with .NET user secrets rather than committing a password
to a settings file:

```bash
cd backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=student_result_portal;Username=YOUR_DB_USER;Password=YOUR_DB_PASSWORD"
```

Replace the example database name, user, and password with your PostgreSQL
settings. `user-secrets init` is needed only once for this project.

The frontend's API base URL is configured in
[`frontend/src/environments/environment.ts`](frontend/src/environments/environment.ts)
and defaults to `http://localhost:5199/api`.

## Run locally

Start the backend from the repository root:

```bash
cd backend
dotnet run --launch-profile http
```

The API listens at `http://localhost:5199`. In Development:

- Swagger UI: <http://localhost:5199/swagger>
- OpenAPI document: <http://localhost:5199/openapi/v1.json>
- Database health check: <http://localhost:5199/api/health/db>

In a second terminal, install and start the frontend:

```bash
cd frontend
npx --yes npm@11.21.3 install
npm start
```

Open <http://127.0.0.1:4200>. The API's Development CORS policy permits both
`http://127.0.0.1:4200` and `http://localhost:4200`. The frontend start script
builds the Angular app and serves the build; rerun it after frontend changes.

## Debug in VS Code

Open the repository root (the folder containing `StudentResultPortal.sln`).
Select **.NET Launch (StudentResultPortal)** in Run and Debug and press **F5**.
The launch configuration builds the backend first, then starts the API on
`http://localhost:5199`.

## API reference

All routes are prefixed with `/api`.

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/Students?className={className}` | List students; optionally filter by class |
| `GET` | `/Students/{rollNumber}` | Get a student |
| `POST` | `/Students` | Create a student |
| `PUT` | `/Students/{rollNumber}` | Update a student |
| `GET` | `/Subjects` | List subjects |
| `GET` | `/Subjects/{subjectCode}` | Get a subject |
| `POST` | `/Subjects` | Create a subject |
| `PUT` | `/Subjects/{subjectCode}` | Update a subject |
| `POST` | `/Reports` | Create a mark/report entry |
| `PUT` | `/Reports/{reportId}` | Update a mark/report entry |
| `GET` | `/Reports/card/{rollNumber}?term={term}` | Get a report card; term defaults to `Final-2026` |
| `GET` | `/Health/db` | Check PostgreSQL connectivity |

The API does not currently have a report-list endpoint. The report-card
response also does not include report IDs, so the marks form requires a
`reportId` to update an existing entry.

## Data model

- **Student:** roll number, full name, class, and creation timestamp.
- **Subject:** subject code and name, maximum marks, and pass marks.
- **Report:** student, subject, exam term, and marks obtained.

A report is unique for each student, subject, and exam term. Student roll
numbers and subject codes are also unique.

## Build and test

Build the .NET solution:

```bash
dotnet build StudentResultPortal.sln
```

Build or test the Angular frontend:

```bash
cd frontend
npm run build
npm test
```

## Repository layout

```text
.
├── .vscode/                 # VS Code debug launch and build task
├── StudentResultPortal.sln  # Root solution containing the backend project
├── backend/                 # ASP.NET Core API
│   ├── Controllers/
│   ├── DTOs/
│   ├── Data/
│   ├── Middleware/
│   ├── Models/
│   ├── Repositories/
│   └── Services/
└── frontend/                # Angular application
    └── src/app/
        ├── core/            # Models and API clients
        ├── features/        # Dashboard, students, subjects, and marks
        └── layout/          # Sidebar and top bar
```

For frontend-specific run details and API mapping, see
[`frontend/README.md`](frontend/README.md). For backend-specific details, see
[`backend/README.md`](backend/README.md).
