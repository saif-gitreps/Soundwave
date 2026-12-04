dotnet build
ef migrations remove
dotnet ef migrations remove --project Infrastrcutre --startup-project Web
dotnet ef migrations add InitialCreate --project Infrastructure --startup-project Web --output-dir Data/Migrations
dotnet ef database update --project Infrastructure --startup-project Web