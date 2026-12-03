# SmartPlan

SE442 Mobile Software Engineering - midterm project covering Labs 1 to 7 in one .NET MAUI (.NET 10) app.

- [Project guide (Arabic)](دليل_المشروع_والتشغيل.md)
- [Lab-by-lab mapping (English)](LABS_MAPPING.md)

## Run

```powershell
dotnet test SmartPlan.Tests/SmartPlan.Tests.csproj
dotnet run --project frontend/SmartPlan.Mobile/SmartPlan.Mobile.csproj -f net10.0-windows10.0.19041.0
dotnet build frontend/SmartPlan.Mobile/SmartPlan.Mobile.csproj -f net10.0-android
```