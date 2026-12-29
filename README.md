# DotnetMvcFirst

First ASP.NET Core MVC project on .NET 10. Web pages use MVC controllers and Razor views. Data lives in PostgreSQL and is accessed through Entity Framework Core.

The project includes:

- public Home and Privacy pages
- a product list
- admin login
- product creation for a signed-in admin
- a signed API `GET /api/products` that returns only name and price

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Docker Desktop
- EF Core tools:

```powershell
dotnet tool install --global dotnet-ef
```

Skip that command if the tool is already installed.

## Run

From the project folder:

```powershell
docker compose up -d
dotnet ef database update
dotnet run --launch-profile http
```

The app opens at [http://localhost:5132](http://localhost:5132).

The HTTPS profile is [https://localhost:7259](https://localhost:7259):

```powershell
dotnet run --launch-profile https
```

Stop the database:

```powershell
docker compose down
```

Data stays in the Docker volume `dotnet_mvc_first_pgdata`. Removing the volume also deletes the database:

```powershell
docker compose down -v
```

## Database

PostgreSQL 16 runs in the Docker container `dotnet-mvc-first-postgres`.

| Item | Value |
| --- | --- |
| Host | `localhost` |
| Port | `5432` |
| Database | `dotnet_mvc_first` |
| User | `dotnetmvc` |
| Password | `MvcFirst_Pg_2026` |

The connection string is in `appsettings.json`.

Migrations create the `products` and `admins` tables. The app does not run migrations or insert data on startup. Run `dotnet ef database update` yourself, and run it again only after a new migration is added.

Create a new migration like this:

```powershell
dotnet ef migrations add MigrationName
dotnet ef database update
```

## Login

Local admin account:

- username: `admin`
- password: `admin`

The password is stored in the database as a hash. The login page is [http://localhost:5132/Account/Login](http://localhost:5132/Account/Login).

The product list is public. The create button and create page are visible only when an admin is signed in.

If the Docker volume is new or was deleted, the tables are empty. Migrations do not insert the admin or any products, so `admin` / `admin` works only while that row exists in the `admins` table.

## Structure

```text
Controllers/          MVC controllers
Controllers/Api/      API controllers
Models/               database entities: Product, Admin
ViewModels/           models for forms and pages
Dtos/                 shapes the API returns to a client
Views/                Razor pages
Data/                 ApplicationDbContext
Migrations/           EF Core migrations
Filters/              API signature check
Security/             HMAC signing and API settings
postman/              Postman collection for the API
```

A **model** is a database record. `Product` has `Id`, `Name`, `Price`, and `CreatedAtUtc`.

A **ViewModel** is the model for one page or form. `ProductCreateViewModel` has only the fields the user enters. The page does not work with the full entity.

A **DTO** (Data Transfer Object) is the shape the API sends out. `ProductDto` returns only `name` and `price`. The client does not see `id` or the created date.

## API

`GET /api/products` returns the product list. The request must include three headers:

| Header | Meaning |
| --- | --- |
| `X-App-Key` | identifies the client |
| `X-Timestamp` | Unix time in seconds |
| `X-Signature` | HMAC-SHA256 signature of the request |

`X-App-Key` says which client is sending the request. The secret key is not sent. It is used to create the signature.

Signature payload:

```text
METHOD
/path?query
timestamp
```

For this endpoint, with no query string:

```text
GET
/api/products
1735460000
```

The signature is HMAC-SHA256 over that text, written as lowercase hex. The server accepts a timestamp within 300 seconds. A wrong key, signature, or expired timestamp returns `401`.

Local keys are in `appsettings.Development.json`, section `ApiClient`:

- `AppKey`: `mvc-first-app`
- `SecretKey`: the value in that same file
- `TimestampToleranceSeconds`: `300`

Example success response:

```json
[
  {
    "name": "Notebook",
    "price": 4.50
  }
]
```

## Postman

In Postman, import this file:

`postman/DotnetMvcFirst API.postman_collection.json`

The collection creates `X-App-Key`, `X-Timestamp`, and `X-Signature` before the signed request. The secret stays in a collection variable and is not sent in a header.

- `Get products` should return `200` and only `name` and `price`
- `Get products without signature` should return `401`

The app must be running on `http://localhost:5132`. More detail is in `postman/README.md`.

## Useful URLs

| Page | URL |
| --- | --- |
| Home | http://localhost:5132/ |
| Products | http://localhost:5132/Products |
| Login | http://localhost:5132/Account/Login |
| New product | http://localhost:5132/Products/Create |
| API | http://localhost:5132/api/products |
