# Movie API

A RESTful Web API for managing movies, actors, genres, reviews and detailed movie information. The project demonstrates layered architecture, separation of concerns, business rule enforcement and testable service-layer design using ASP.NET Core and C#.



##### Technologies

* C# and .NET 10
* ASP.NET Core Web API
* Entity Framework Core and SQL Server
* LINQ and asynchronous programming
* OpenAPI and Scalar
* JSON Patch (System.Text.Json)
* xUnit, Moq and MockQueryable
* ILogger for structured logging
* 

##### Features

* CRUD operations for movies and actors.
* Movie reviews, genres and movie details.
* Many-to-many relationships between movies and actors.
* Normalized genre data with a one-to-many relationship between genres and movies.
* Filtering, searching, sorting and pagination.
* Strongly typed paginated responses with metadata.
* Partial updates of movies and movie details in a single JSON Patch request.
* Centralized exception handling with custom exceptions and ProblemDetails.
* Business validation and structured logging.
* Background service for review cleanup.
* Service-layer unit tests using mocked dependencies.



##### Architecture

The solution follows a layered approach inspired by Clean Architecture. Controllers delegate business operations to services through service contracts. Services use repository abstractions and Unit of Work rather than accessing the database directly.

|Project|Responsibility|
|-|-|
|`MovieApi`|Application host, dependency injection, configuration, middleware and background services|
|`MoviePresentation`|Controllers and HTTP endpoints|
|`MovieCore`|Domain models, DTOs, repository contracts, exceptions, business rules and pagination models|
|`MovieService.Contracts`|Service interfaces and IServiceManager|
|`MovieService`|Business logic, validation, DTO mapping and ServiceManager|
|`MovieData`|EF Core DbContext, repositories, Unit of Work and migrations|
|`MovieService.Tests`|Unit tests for the service layer|

```mermaid
flowchart TD
    Client --> Host\[MovieApi / HTTP pipeline]
    Host --> Presentation\[MoviePresentation]
    Presentation --> Contracts\[MovieService.Contracts]
    Contracts -. implemented by .-> Services\[MovieService]
    Services --> Core\[MovieCore / Repository contracts]
    Data\[MovieData] -. implements .-> Core
    Data --> SQL\[(SQL Server)]
    Tests\[MovieService.Tests] --> Services
```

The host registers dependencies using dependency injection. Repository implementations share a DbContext through Unit of Work, and ServiceManager provides access to the individual services.



##### Getting started

##### Prerequisites

* .NET 10 SDK
* SQL Server (for example, SQL Server Developer Edition)
* Visual Studio with ASP.NET and web development support, or the .NET CLI
* EF Core CLI tools if using the command-line migration instructions



##### Configuration

Open the solution in Visual Studio or navigate to the repository root in a terminal.

Configure the `MovieApiContext` connection string. For local development with a default SQL Server instance and Windows authentication, use .NET user secrets:

```powershell
dotnet user-secrets init --project MovieApi
dotnet user-secrets set "ConnectionStrings:MovieApiContext" "Server=localhost;Database=MovieApiDb;Trusted\_Connection=True;TrustServerCertificate=True;" --project MovieApi
```

Adjust the server and database names to match your environment. The certificate setting above is intended for local development only. Do not commit credentials or production secrets to source control.



##### Restore and initialize the database

```powershell
dotnet restore
dotnet build
dotnet ef database update --project MovieData --startup-project MovieApi
```

Alternatively, in the Visual Studio Package Manager Console:

```powershell
Update-Database -Project MovieData -StartupProject MovieApi
```



##### Run the API

```powershell
dotnet run --project MovieApi
```

Alternatively, set `MovieApi` as the startup project in Visual Studio and press F5.

Use the localhost URL displayed in the console. In the Development environment, interactive API documentation is available through Scalar at `/scalar/v1` and the OpenAPI document at `/openapi/v1.json`.



##### API endpoints

##### Movies

|Method|Endpoint|Description|
|-|-|-|
|GET|`/api/movies`|List movies with filtering, sorting and pagination|
|GET|`/api/movies/{id}`|Get a movie by ID|
|POST|`/api/movies`|Create a movie|
|PUT|`/api/movies/{id}`|Update a movie|
|PATCH|`/api/movies/{id}`|Partially update a movie and its details|
|DELETE|`/api/movies/{id}`|Delete a movie|

### 

##### Movie details, reviews and actor relationships

|Method|Endpoint|Description|
|-|-|-|
|GET|`/api/movies/{id}/details`|Get detailed movie information|
|POST|`/api/movies/{id}/details`|Create movie details|
|PUT|`/api/movies/{id}/details`|Update movie details|
|GET|`/api/movies/{id}/reviews`|List movie reviews|
|POST|`/api/movies/{id}/reviews`|Add a review|
|POST|`/api/movies/{movieId}/actors/{actorId}`|Assign an actor to a movie|
|DELETE|`/api/movies/{movieId}/actors/{actorId}`|Remove an actor from a movie|

### 

##### Actors and genres

|Method|Endpoint|Description|
|-|-|-|
|GET|`/api/actors`|List actors|
|GET|`/api/actors/{id}`|Get an actor|
|POST|`/api/actors`|Create an actor|
|PUT|`/api/actors/{id}`|Update an actor|
|DELETE|`/api/actors/{id}`|Delete an actor|
|GET|`/api/genres`|List genres|
|GET|`/api/genres/{id}`|Get a genre|

Refer to the generated OpenAPI documentation for the complete current endpoint contract.



##### Request examples

##### Filtering, sorting and pagination

```http
GET /api/movies?genre=Drama\&sortBy=year\&desc=true\&page=1\&pageSize=10
```

Pagination defaults to page 1 and 10 items per page. The maximum page size is 100. List endpoints return a strongly typed `PagedResult<T>` containing items and pagination metadata.

Example response (illustrative data):

```json
{
  "items": \[
    {
      "id": 1,
      "title": "Example Movie",
      "year": 2024,
      "genreId": 3,
      "genre": "Drama",
      "duration": 120
    }
  ],
  "metadata": {
    "totalItems": 1,
    "currentPage": 1,
    "totalPages": 1,
    "pageSize": 10,
    "hasPrevious": false,
    "hasNext": false
  }
}
```


##### Create a movie

Use an existing genre ID from `GET /api/genres`.

```http
POST /api/movies
Content-Type: application/json
```

```json
{
  "title": "Example Movie",
  "year": 2024,
  "duration": 120,
  "genreId": 3
}
```


##### Partial update with JSON Patch

For an existing movie with movie details:

```http
PATCH /api/movies/1
Content-Type: application/json-patch+json
```

```json
\[
  { "op": "replace", "path": "/duration", "value": 135 },
  { "op": "replace", "path": "/details/budget", "value": 750000 }
]
```

The service validates the patched data and applicable business rules before saving the changes.


##### Business rules

|Rule|Description|
|-|-|
|Unique movie title|Duplicate movie titles are not allowed.|
|Valid genre|A movie must reference an existing genre.|
|Review limit|A movie may have a maximum of 10 reviews.|
|Older movies|Movies older than 20 years may have a maximum of 5 reviews.|
|Actor assignment|An actor cannot be assigned to the same movie twice.|
|Budget|Movie budgets cannot be negative.|
|Documentary actors|A documentary may have a maximum of 10 actors.|
|Documentary budget|A documentary budget cannot exceed 1,000,000.|

A periodic background service is designed to remove excess older reviews for movies older than 20 years, keeping the five most recent reviews. It runs while the API host is active.


##### Error handling

Services throw custom exceptions independently of HTTP-specific controller methods. Exception middleware translates these exceptions into HTTP responses using ProblemDetails. ASP.NET Core model validation and status code pages complement the exception middleware.

|Status|Meaning|
|-|-|
|200|OK|
|201|Created|
|204|No Content|
|400|Bad Request — invalid input or business validation|
|404|Not Found — missing resource|
|405|Method Not Allowed|
|406|Not Acceptable — unsupported response format|
|409|Conflict — business rule violation|
|415|Unsupported Media Type|
|500|Internal Server Error — unexpected failure|

Example error response (`application/problem+json`):

```json
{
  "type": "about:blank",
  "title": "Not Found",
  "status": 404,
  "detail": "Movie with ID 999 was not found.",
  "instance": "/api/movies/999",
  "traceId": "example-trace-id"
}
```

Unexpected server errors are logged without exposing internal exception details to the client.


##### Logging

The application uses `ILogger<T>` and structured log messages. Log levels can be configured in `appsettings.json` and `appsettings.Development.json`.

During development, logs can be viewed in the application console or the Visual Studio Output window (`Ctrl+Alt+O`). Trace identifiers help correlate error responses with log entries.


##### API Versioning using URL segments

* Support for API versions 1.0 and 2.0.
* Version-specific DTOs.
* Version-specific Swagger documentation.


##### Unit testing

The `MovieService.Tests` project uses xUnit and Moq to test service behavior independently of SQL Server and the HTTP pipeline. MockQueryable supports asynchronous repository queries.

Example test scenarios:

* Retrieving an existing actor returns the expected DTO.
* Retrieving a missing actor throws `ActorNotFoundException`.
* Creating an actor calls the repository and saves changes exactly once.
* Creating a movie with an invalid genre throws `GenreNotFoundException` without saving changes.


Run the tests using Visual Studio Test Explorer or:

```powershell
dotnet test MovieService.Tests/MovieService.Tests.csproj
```



##### Future improvements

* Integration tests for endpoints, database operations and ProblemDetails responses.
* Authentication and authorization.
* Concurrency-safe enforcement of business rules.
* CI/CD with automated build and test execution.
* Deployment configuration and production monitoring.
* 

##### Author

Eva Sandström

Developed as a learning project to demonstrate modern C# backend development, REST API design, layered architecture and software testing.

