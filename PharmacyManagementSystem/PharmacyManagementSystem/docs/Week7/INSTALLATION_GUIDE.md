# Installation Guide — Windows

## Prerequisites
- Windows operating system (the project uses WPF).
- .NET 11 SDK. The development machine reported SDK 11.0.100.
- Alternatively, Visual Studio with the .NET desktop development workload.

Check SDKs and runtimes:
```powershell
dotnet --list-sdks
dotnet --list-runtimes
```

## Download
```powershell
git clone https://github.com/deya-ghanem/pharmacy-management-system.git
cd pharmacy-management-system
```

## Restore, build, run
From the folder containing `PharmacyManagementSystem.csproj`:
```powershell
dotnet restore
dotnet build
dotnet run
```
Alternatively, open the solution/project in Visual Studio, allow NuGet restore, select the WPF project as startup project, and press F5.

## Database initialization
At startup, `Database.Initialize()` creates `%LOCALAPPDATA%\PharmacyManagementSystem\pharmacy.db` and the `Medicines`, `Sales`, and `SaleItems` tables if they do not exist. Initial medicines are inserted only when the medicine table is empty.

## Smoke test
1. Start the application.
2. Add a medicine with a unique barcode.
3. Confirm it appears in the medicine list.
4. Search by name and barcode.
5. Create a sale using a positive quantity within stock.
6. Confirm the sale and verify the stock decrease.
7. Verify that the sale record is persisted in SQLite.

## Troubleshooting
- Target framework/SDK error: install .NET 11 SDK.
- NuGet error: check network access and retry `dotnet restore`.
- Database access error: check write permission to `%LOCALAPPDATA%`.
- Duplicate barcode: use a unique barcode.

Record actual output and screenshots in `REPRODUCIBILITY_TESTS.xlsx`. Do not mark an unexecuted step as PASS.
