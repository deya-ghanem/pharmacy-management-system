# Development Stage 5 — Integration, Installation and Reproducibility

**Project:** Pharmacy Management System  
**Student:** Deya Ghanem  
**Student ID:** 220513098  
**Academic year:** 2026–2027  
**Repository:** https://github.com/deya-ghanem/pharmacy-management-system

## Objective
Prepare the integrated WPF/SQLite application so another developer can clone, configure, build, run and test it using repository documentation.

## Integrated components
WPF interface, `Medicine` model, SQLite data access, and the `Medicines`, `Sales`, and `SaleItems` tables.

## Technical configuration
The project targets `net11.0-windows`, uses WPF, and references `Microsoft.Data.Sqlite` 11.0.0. Installed SDKs: 9.0.321 and 11.0.100. The .NET 11 SDK and `Microsoft.WindowsDesktop.App` 11.0.0 runtime are installed. The application uses a local SQLite database under `%LOCALAPPDATA%`; no separate database server is required for this prototype.

## Reproducibility test results (2026-11-30)
| ID | Test | Result | Observation |
|---|---|---|---|
| R01 | Clone repository | PASS | Git clone completed; 189 objects received, 3.00 MiB. |
| R02 | Install dependencies | PASS | `dotnet restore` completed successfully in 3.1 seconds. |
| R03 | Configure project | PASS | `.slnx`, `.csproj`, WPF files, `Data`, and `Models` were present; project configuration matched the documented target and package. |
| R04 | Build project | PASS | `dotnet build` succeeded in 2.9 seconds; application DLL was produced. |
| R05 | Main use case | PASS | Sold 2 Paracetamol at 27.00 each; total 54.00; stock changed 98 → 96. |
| R06 | Manual smoke / persistence test | PASS | After application restart, Paracetamol stock remained 96. |

R06 records a manual smoke test for persistence and does not imply that a full automated test suite was executed. The tested commit hash and exact Windows build were not captured.

## Problems and corrections
During the first restore attempt, the command was run from the parent directory that did not contain a project or solution file. The command was rerun from the cloned repository root, where `PharmacyManagementSystem.slnx` is located, and restore succeeded. No project-code correction was required.

## Documentation prepared
- `README.md`
- `DEPENDENCIES.md`
- `INSTALLATION_GUIDE.md`
- `INTEGRATION_REPORT.md`
- `REPRODUCIBILITY_TESTS.xlsx`

## Remaining submission actions
Add the screenshots to the `docs/Week7/evidence/` folder if required, update the cumulative graduation report, and push the updated Week 7 documentation to GitHub.
