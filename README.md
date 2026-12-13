# MICR Cheque Processing System (database & web layer)

An ASP.NET Core MVC app (.NET 9) with Entity Framework Core and SQL Server, holding the reference data behind a MICR cheque processing workflow. Built with a teammate during my banking internship.

The full layered version of the system is in [kbweeb/Micr](https://github.com/kbweeb/Micr).

## Data model

`Bank` · `BankBranch` · `RegionZone` · `CustomerProfile` · `UserProfile` · `AccountType` · `BookType` · `NumberOfLeaflet` · `Currency` · `TransactionCode` · `Status` · `ApprovalStatus`

## Run it

1. Install the .NET 9 SDK and SQL Server (Express is enough).
2. In `MicrDbChequeProcessingSystem/appsettings.json`, point the connection string at your instance:
   ```json
   "MicrDbConnection": "Server=localhost\\SQLEXPRESS;Database=MicrDB;Trusted_Connection=True;TrustServerCertificate=True;"
   ```
3. Create the database from the models, then run:
   ```bash
   cd MicrDbChequeProcessingSystem
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   dotnet run
   ```
