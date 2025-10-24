Contract Monthly Claim - Functional MVC Prototype (Basic workflow)
---------------------------------------------------------------

What's included:
- ASP.NET Core MVC project (net6.0) with EF Core (SQLite) integration.
- Models, DbContext, Controllers, and Razor Views for basic claim submission, listing, detail viewing, file uploads, and simple approval actions.
- Attachments saved to wwwroot/uploads.

How to run:
1. Ensure .NET 6 SDK is installed.
2. From the project folder (where ContractMonthlyClaim.csproj is), run:
   dotnet restore
3. Add EF tools if you don't have them:
   dotnet tool install --global dotnet-ef
4. Create the initial migration and update the SQLite DB:
   dotnet ef migrations add InitialCreate
   dotnet ef database update
5. Run the app:
   dotnet run
6. Open your browser to https://localhost:5001 or http://localhost:5000

Notes & Constraints:
- Authentication is intentionally omitted for the prototype; approval actions are available to anyone for demo purposes.
- For real deployment, add ASP.NET Identity and secure file storage.
- The LecturerID and UploadedBy fields are stubbed to '1' for demo.

Files of interest:
- Program.cs : app startup and DI
- Data/ApplicationDbContext.cs : EF Core DbContext
- Controllers/ClaimsController.cs : main logic for claims
- Views/Claims/* : Razor views for index/create/details
- wwwroot/uploads : uploaded files
