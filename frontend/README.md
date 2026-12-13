# Student Result Portal UI

Angular frontend for the Student Result Portal API. Student, subject, and
report-card data comes from the .NET API; no demo records are substituted when
the API or database is unavailable.

## Run locally

Requirements: Node.js and npm.

```bash
npx --yes npm@11.21.3 install
npm start
```

`npm start` builds the Angular application and serves it at
[http://127.0.0.1:4200](http://127.0.0.1:4200). Re-run it after UI changes to
refresh the static preview.

In another terminal, start the API from the repository root:

```bash
cd backend
dotnet run --launch-profile http
```

The API uses the configured `DefaultConnection` PostgreSQL connection string.
Development CORS permits the Angular origins `http://127.0.0.1:4200` and
`http://localhost:4200`.

## API mapping

| UI | API |
| --- | --- |
| Student directory and add/edit form | `GET`, `POST`, `PUT /api/Students` |
| Subject directory and add/edit form | `GET`, `POST`, `PUT /api/Subjects` |
| Report-card search and marks table | `GET /api/Reports/card/{rollNumber}?term=...` |
| Create a mark | `POST /api/Reports` |
| Update a mark | `PUT /api/Reports/{reportId}` |

The API has no report-list endpoint and the report-card response contains no
report IDs. The mark form therefore asks for the report ID when updating; a
successful create returns the ID to use.

## Angular structure

- `src/app/core/models/`: TypeScript interfaces corresponding to the C# DTOs.
- `src/app/core/services/`: typed `HttpClient` API clients and API error handling.
- `src/app/layout/`: shared sidebar and topbar.
- `src/app/features/dashboard/`: API-backed report card, summary cards, marks table.
- `src/app/features/students/`: student list and create/edit form.
- `src/app/features/subjects/`: subject list and create/edit form.
- `src/app/features/marks/`: mark creation and update form.
- `src/environments/environment.ts`: local API base URL.
