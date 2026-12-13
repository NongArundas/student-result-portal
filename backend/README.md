# ASP.NET Core API

This folder contains the Student Result Portal .NET API, its controllers,
services, repositories, models, DTOs, and PostgreSQL configuration.

Run it from this directory:

```bash
dotnet run --launch-profile http
```

The API listens at `http://localhost:5199`. Configure the PostgreSQL
`DefaultConnection` in user secrets or local configuration before using
database-backed endpoints. Development CORS permits the Angular app on
`http://127.0.0.1:4200` and `http://localhost:4200`.

The Angular frontend is in the sibling `frontend/` directory.
