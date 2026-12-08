# ClubTask

ClubTask is an ASP.NET Core Web API for managing polo clubs, their locations, and their images. It provides searchable club lists, country and city lookups, document uploads, and club soft deletion and restoration.

## Tech stack

- .NET 10 and ASP.NET Core Web API
- EF Core and SQL Server
- Clean Architecture, CQRS, and Vertical Slice Architecture
- Swagger UI and Serilog

## Project structure

| Project | Responsibility |
| --- | --- |
| `ClubTask.Domain` | Club, Country, City, and Document entities, audit fields, and file type enum |
| `ClubTask.Application` | Commands, queries, validators, handlers, DTOs, and the shared Result pattern |
| `ClubTask.Infrastructure` | SQL Server DbContext, entity configurations, migrations, and the audit and soft-delete interceptor |
| `ClubTask.Api` | Controllers, HTTP response mapping, dependency registration, and Swagger setup |

Controllers call the Application handlers. Handlers use `IAppDbContext` for persistence. A club belongs to a city, and the city determines its country. A club image is a separate Document linked by `ImageDocumentId`.

## Run locally

Install the .NET 10 SDK and use SQL Server or SQL Server LocalDB. Run the commands from the solution root.

1. Configure `ConnectionStrings:ClubTask` in `ClubTask.Api/appsettings.Development.json`. For SQL Server LocalDB on Windows, use:

   ```json
   {
     "ConnectionStrings": {
       "ClubTask": "Server=(localdb)\\MSSQLLocalDB;Database=ClubTask;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True"
     },
     "Database": {
       "ApplyMigrationsOnStartup": true
     }
   }
   ```

   Merge these keys into your existing settings. Use a local secret or the `ConnectionStrings__ClubTask` environment variable if your connection string contains credentials.

2. Restore and run:

   ```powershell
   dotnet restore
   dotnet run --project ./ClubTask.Api/ClubTask.Api.csproj --launch-profile https
   ```

   In Visual Studio, set `ClubTask.Api` as the startup project and press **F5** with the `https` profile.

3. Open [Swagger UI](https://localhost:7272/swagger/index.html). If your launch profile uses a different port, use the URL shown at startup.

With `Database:ApplyMigrationsOnStartup` enabled, the API applies checked-in migrations on startup. To apply them manually from the Visual Studio Package Manager Console with EF Core Tools installed:

```powershell
Update-Database -Project ClubTask.Infrastructure -StartupProject ClubTask.Api -Context AppDbContext -Args '--environment Development'
```

## API endpoints

All paths below are relative to `/api/admin`.

| Method | Path | Purpose |
| --- | --- | --- |
| POST | `/clubs` | Create a club from its details, country, city, and optional image |
| GET | `/clubs` | Search, filter, sort, and paginate active clubs |
| GET | `/clubs/{id}` | Get one club with its location and image metadata |
| PUT | `/clubs/{id}` | Update the full club record |
| PATCH | `/clubs/{id}/polo-camps` | Set `showInPoloCamps` to `true` or `false` |
| DELETE | `/clubs/{id}` | Soft-delete a club |
| PATCH | `/clubs/{id}/restore` | Restore a soft-deleted club |
| POST | `/countries` | Add a country with a unique two-letter code |
| GET | `/countries` | List active countries with search, sorting, and pagination |
| GET | `/countries/{id}` | Get a country by ID |
| POST | `/cities` | Add a city to an existing country |
| GET | `/cities/{id}` | Get a city and its country |
| GET | `/cities?countryId={id}` | List cities in a country with optional search and pagination |
| POST | `/documents` | Upload a file using the multipart field `file` |
| GET | `/documents` | List document metadata with pagination |
| GET | `/documents/{id}/content` | View an image or download a PDF |
| DELETE | `/documents/{id}` | Soft-delete an image that is not linked to an active club |

### Create a club

1. Find or create a country.
2. Find or create a city in that country.
3. If the club needs an image, upload a PNG, JPEG, or WEBP document and copy its ID from the response.
4. Send a request to `POST /api/admin/clubs`. Replace the numeric IDs with values returned by your API.

```json
{
  "name": "Cairo Polo Club",
  "locationUrl": "https://maps.google.com/?q=Cairo",
  "contactNumber": "+201001234567",
  "showInPoloCamps": true,
  "countryId": 1,
  "cityId": 1
}
```

Add `documentId` with the uploaded image ID to link an image during creation. The full update endpoint currently requires a document ID, even though creation allows clubs without an image. Uploads accept PNG, JPEG, WEBP, and PDF up to 5 MB. Only images can be linked to a club.

### List and filter clubs

```http
GET /api/admin/clubs?page=1&pageSize=20&search=Cairo&countryId=1&showInPoloCamps=true&sortBy=name&sortDirection=asc
```

The list also accepts `cityId`, `hasImage`, `createdFromUtc`, and `createdToUtc`. Sort fields are `name`, `city`, `country`, `createdAtUtc`, and `updatedAtUtc`. Pagination metadata includes `page`, `pageSize`, `totalCount`, and `totalPages`.

## Results and auditing

Handlers use `Result<T>` for expected outcomes. The API maps validation, missing records, and conflicts to `400`, `404`, and `409` with Problem Details. Successful reads and edits return `200`, creation returns `201`, and successful club deletion and restoration return `204`.

The EF Core interceptor records audit timestamps and applies soft deletes. Query filters hide deleted records from ordinary reads. Login and JWT authentication have yet to be implemented in the current local setup, so audit account IDs remain null for requests without an authenticated identity.
