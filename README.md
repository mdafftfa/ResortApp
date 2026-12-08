# ResortApp

ASP.NET Core MVC resort booking application for villa discovery and availability, bookings, Stripe Checkout payments, administration, and document exports.

## Stack

| Area | Technology |
|---|---|
| Framework | .NET 10, ASP.NET Core MVC |
| Database | Microsoft SQL Server |
| ORM and migrations | Entity Framework Core |
| Authentication | ASP.NET Core Identity |
| Payments | Stripe Checkout |
| Document exports | Syncfusion |
| Frontend | Razor Views, Bootstrap, JavaScript, ApexCharts |

## Requirements

- .NET 10 SDK (the repository pins SDK `10.0.100` with feature-band roll-forward).
- SQL Server reachable from the application, with a SQL-authenticated database login.
- Stripe secret key and Syncfusion license key when using those features.

## Local setup

```bash
git clone https://github.com/mdafftfa/ResortApp.git
cd ResortApp
dotnet restore ResortApp.slnx
```

Set local database credentials with User Secrets:

```bash
dotnet user-secrets set DB_HOST "localhost,1433" --project src/ResortApp.Web
dotnet user-secrets set DB_DATABASE "ResortAppDb" --project src/ResortApp.Web
dotnet user-secrets set DB_USERNAME "<sql-user>" --project src/ResortApp.Web
dotnet user-secrets set DB_PASSWORD "<sql-password>" --project src/ResortApp.Web
```

For local SQL Server instances using a self-signed certificate only:

```bash
dotnet user-secrets set DB_TRUST_SERVER_CERTIFICATE true --project src/ResortApp.Web
```

Optional service keys:

```bash
dotnet user-secrets set Stripe:SecretKey "sk_test_..." --project src/ResortApp.Web
dotnet user-secrets set Syncfusion:LicenseKey "<license-key>" --project src/ResortApp.Web
```

Run the app:

```bash
dotnet run --project src/ResortApp.Web
```

Open `http://localhost:5273` or `https://localhost:7033`. Startup connects to SQL Server, applies pending migrations, and seeds roles and an administrator. Configure the database before running.

## Configuration

Environment variables override `appsettings.json` and User Secrets. Use double underscores for nested keys, e.g. `Stripe__SecretKey`.

| Setting | Required | Description |
|---|---:|---|
| `DB_HOST` | Yes | SQL Server host; optional port, e.g. `localhost,1433` |
| `DB_DATABASE` | Yes | Database name |
| `DB_USERNAME` | Yes | SQL login |
| `DB_PASSWORD` | Yes | SQL password |
| `DB_TRUST_SERVER_CERTIFICATE` | No | Defaults to `false`; enable only for trusted local development scenarios |
| `Stripe:SecretKey` | Payments | Stripe server-side key; Checkout currently does not use a publishable key |
| `Syncfusion:LicenseKey` | Exports | Syncfusion license key |
| `ASPNETCORE_ENVIRONMENT` | Hosting | Set to `Production` when deployed |
| `ASPNETCORE_URLS` | Hosting | Listening address, e.g. `http://127.0.0.1:8080` |

`src/ResortApp.Web/appsettings.Example.json` shows the configuration shape. Never commit real credentials; use a secret store or protected environment variables. Rotate any credentials that have been exposed.

## Build, tests, and coverage

```bash
dotnet build ResortApp.slnx --configuration Release
dotnet test
```

The test runner prints each test's `Passed` or `Failed` result. The current unit tests cover:

| Test group | Coverage |
|---|---|
| Amenity service | Create/update, validation, retrieval, deletion, missing records, repository errors |
| Villa service | Create/update/delete, image file handling, retrieval, availability |
| Villa number service | Create/update/delete, retrieval, existence checks, missing records, repository errors |
| Booking service | Creation/retrieval, user and status filters, status transitions, check-in/out, payment identifiers, checked-in rooms |
| Dashboard service | Revenue, booking/customer/user summaries, radial and time-series chart data |
| Availability rules | Room counts across dates, overlapping bookings, villa filtering, chart ratios |
| Database configuration | Required settings, connection-string values, certificate defaults, invalid/missing values |

The last reported run passed **66 tests**; this is not 100% feature or code coverage. MVC/browser flows, real SQL Server persistence and migrations, Identity persistence, and Stripe network interactions are not covered by the current unit suite. Theory input rows count as separate cases.

List tests or collect coverage:

```bash
dotnet test tests/ResortApp.Test/ResortApp.Test.csproj --list-tests
dotnet test tests/ResortApp.Test/ResortApp.Test.csproj --collect:"XPlat Code Coverage"
```

Coverage output is written below `tests/ResortApp.Test/TestResults/`. Coverage measures executed code, not whether all expected behaviors have been tested.

## Database migrations

The app applies pending migrations at startup; its SQL login therefore needs permission to update the schema. For production, back up data and review migration SQL before deployment.

Install the matching EF CLI tool if needed:

```bash
dotnet tool install --global dotnet-ef --version 10.*
```

Create/apply migrations or generate a reviewable SQL script:

```bash
dotnet ef migrations add <MigrationName> --project src/ResortApp.Infrastructure --startup-project src/ResortApp.Web
dotnet ef database update --project src/ResortApp.Infrastructure --startup-project src/ResortApp.Web
dotnet ef migrations script --project src/ResortApp.Infrastructure --startup-project src/ResortApp.Web --output migrations.sql
```

## Initial administrator

The initializer seeds roles and this account on first setup:

- Email: `admin@resortapp.com`
- Initial password: `Admin123*`

Change the password immediately after first login. Do not expose the app publicly with the default credentials.

## Publish and deploy

Publish a framework-dependent build:

```bash
dotnet publish src/ResortApp.Web/ResortApp.Web.csproj -c Release -o ./publish
```

Install the .NET 10 ASP.NET Core Runtime on the server. Configure all `DB_*`, Stripe, and Syncfusion settings outside the publish directory. For production, use HTTPS, a valid SQL Server TLS certificate (`DB_TRUST_SERVER_CERTIFICATE=false`), restricted service/database accounts, writable permissions only for required upload/export folders, and database backups. Change the seeded admin password.

### Linux / systemd

Copy `publish/` to `/var/www/resortapp`. Create a protected environment file such as `/etc/resortapp/resortapp.env` with the required settings, then create `/etc/systemd/system/resortapp.service`:

```ini
[Unit]
Description=ResortApp
After=network.target

[Service]
WorkingDirectory=/var/www/resortapp
ExecStart=/usr/bin/dotnet /var/www/resortapp/ResortApp.Web.dll
Restart=always
User=resortapp
EnvironmentFile=/etc/resortapp/resortapp.env

[Install]
WantedBy=multi-user.target
```

Restrict the environment file (e.g. root-owned, mode `600`), and grant the service account only the required file access. Start and inspect:

```bash
sudo systemctl daemon-reload
sudo systemctl enable --now resortapp
sudo systemctl status resortapp
sudo journalctl -u resortapp -f
```

### Docker

The repository does not include a Dockerfile. This example builds and publishes the web app:

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/ResortApp.Web/ResortApp.Web.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "ResortApp.Web.dll"]
```

Build and run with a protected environment file containing the required settings:

```bash
docker build -t resortapp .
docker run --rm -p 8080:8080 --env-file /path/to/resortapp.env resortapp
```

For a database container, set `DB_HOST` to its network service name. Never bake secrets into an image.

### Windows / IIS

Install the .NET 10 Hosting Bundle, publish the app, configure the IIS application pool as **No Managed Code**, set production environment variables, grant the app identity required upload/export access, and configure HTTPS.

### Reverse proxy

The app does not currently configure forwarded headers. Before deploying behind Nginx or another proxy, configure trusted forwarded headers and verify HTTPS redirects and external Stripe return URLs.

## Troubleshooting

- **Missing DB settings:** set `DB_HOST`, `DB_DATABASE`, `DB_USERNAME`, and `DB_PASSWORD` for the Web project or hosting environment.
- **SQL connection/TLS error:** verify SQL Server reachability, database/login permissions, and certificate trust. Do not bypass certificate validation in production.
- **EF CLI cannot load configuration:** run commands from the repository root with both `--project` and `--startup-project`.
- **Stripe/Syncfusion failure:** check the corresponding key, account mode/license, and deployed environment configuration.

## Security

Never commit or share credentials. Use HTTPS and trusted database TLS in production; rotate exposed secrets; restrict database, service-account, and filesystem permissions; back up data before migrations.
