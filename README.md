# Framework Base

A sample of a layered .NET application on .NET Framework 4.8.1: domain classes, Entity Framework 6
bounded contexts with repositories and units of work, and an ASP.NET MVC 5 web app with sign-in
(ASP.NET Identity).

## Projects

| Project | What it holds |
|---|---|
| `Base.Classes` | Domain classes |
| `Base.Data`, `Base.DataMappings` | Shared context code and mappings |
| `Base.BoundedContext*` | One Entity Framework context per area: customers, orders, returns and sales |
| `Base.Web` | MVC web app with registration, sign-in and account management |
| `Base.Test` | Data layer tests |

## Run it

You need Windows, Visual Studio 2022 with the web workload, the .NET Framework 4.8.1 Developer Pack and
SQL Server LocalDB. Open `FrameworkBase.sln` and start the `Base.Web` project. The sign-in database is
created on first use.

The email and text message services are empty placeholders, so confirmation codes are not sent.

## Test it

Run the tests from Test Explorer. They create and delete their own LocalDB database.

## License

View-only: you may read this code, but not use it without permission. See [LICENSE](LICENSE).
