# System Integration Report

## Components
- WPF interface: `MainWindow.xaml` and code-behind.
- Data model: `Models/Medicine.cs`.
- Data access: `Data/Database.cs`.
- Persistence: local SQLite database.

## Integrated workflow
The WPF event handlers call database operations and refresh displayed data. `Database.Initialize()` creates the `Medicines`, `Sales`, and `SaleItems` tables. `CreateSale()` validates the requested quantity and available stock, inserts the sale and sale item, updates medicine stock, and commits the operations in one transaction. Exceptions trigger rollback.

The database file is stored under `%LOCALAPPDATA%\\PharmacyManagementSystem\\pharmacy.db`.

## Week 7 clean-clone validation (2026-11-30)
The repository was cloned successfully from GitHub (189 objects; 3.00 MiB received). `dotnet restore` completed successfully. The solution and project files were present. `dotnet build` succeeded for `net11.0-windows` and produced the application DLL.

The WPF application launched from the cloned repository. A manual sale test selected Paracetamol, sold 2 units at 27.00 each, and displayed a total of 54.00 with a successful stock-update confirmation. The medicine list showed stock decrease from 98 to 96. After closing and restarting the application, the quantity remained 96, demonstrating SQLite persistence across application restarts.

## Scope and limitations
These are manual reproducibility and smoke-test results, not a claim that a comprehensive automated test suite was run. The tested commit hash and Windows build were not captured. Screenshots were supplied during the test session; they should be added to `evidence/` before final submission if the assignment requires evidence files in the repository.
