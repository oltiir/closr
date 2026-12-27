# Closr – Detailed Design: Shared data access

This part of the detailed design covers the data access that all three modules share. The modules'
own classes are described in their own parts of the DDD.

All three modules use one database class, `ClosrDbContext`, in `Closr.Data`. Each module adds its
tables with one `DbSet` line and keeps the table setup in its own folder (`Closr.Data.Inbox`,
`.Customers`, `.Orders`). A module reads and writes only its own tables (section 7 of the document).

| Class | Layer | Responsibility |
|:--|:--|:--|
| `ClosrDbContext` | Data | The database session over PostgreSQL (EF Core + Npgsql); holds every module's tables. |
| `DataServiceCollectionExtensions` | Data | `AddClosrData(connectionString)`: connects `ClosrDbContext` to PostgreSQL and adds a database health check. `MigrateClosrData()`: applies the migrations the database does not have yet. |
| `BusinessServiceCollectionExtensions` | Business | `AddClosrBusiness(connectionString)`: sets up the business layer and calls `AddClosrData`. Each module registers its services here. `UpdateClosrDatabase()`: calls `MigrateClosrData`. |

`Closr.Api` reads `ConnectionStrings:Closr` and calls only the business layer's methods
(`AddClosrBusiness`, `UpdateClosrDatabase`), so it never names a data-layer type. The `/health` endpoint reports whether the API can reach the database.

In development, the API calls `UpdateClosrDatabase` when it starts, so every member's local database
gets the other modules' migrations without running a command.
