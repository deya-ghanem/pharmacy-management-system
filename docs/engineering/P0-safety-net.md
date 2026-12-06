# Phase 0 — Safety net

Phase 0 adds the tooling and tests needed to refactor safely. **No application behaviour was changed.**

## What was added

| Area | Change |
|---|---|
| Baseline | Annotated tag `baseline-week7` on `a111d22` (source identical to the analysed `7db4b2b`; README-only difference). |
| Data protection | `.gitignore` blocks `*.db`, `*.db-wal`, `*.db-shm`, `*.db-journal`, `*.sqlite*`; only the synthetic fixture is allowed. CI fails if any other database file is tracked. |
| Build tooling | `global.json` (SDK 11.0.100, roll forward to latest feature band), `Directory.Build.props`, `Directory.Packages.props` (central package versions), `.editorconfig`. |
| Legacy code seam | `Data/Database.cs`: the path is now held in a field with internal `UseDatabasePath`, `CurrentPath`, `DefaultPath`. The application never calls `UseDatabasePath`, so the production path (`%LOCALAPPDATA%\PharmacyManagementSystem\pharmacy.db`) is unchanged and pinned by a test. |
| Tests | `tests/PharmacyManagementSystem.Legacy.Tests` (xUnit): 46 characterization tests of the data layer, temp databases only. |
| Fixture | `Fixtures/v0_baseline_fixture.sql` + `.db`: the exact v0 schema with **synthetic** data mirroring the Week 7 evidence. Tests copy it; they never open it in place. |
| CI | `.github/workflows/ci.yml` on `windows-latest`: DB-file guard, restore, build, test (TRX + coverage artifacts), informational vulnerable-package report. |

## Running the tests

```
dotnet test PharmacyManagementSystem/PharmacyManagementSystem.slnx
```

Requires the .NET 11 SDK on Windows. Tests never touch the real database: a module initializer redirects
`Database` to a temp folder before any test runs, and `TempDatabase` refuses to continue if the path is not inside it.

## What is and is not automated

The legacy input rules (empty name, date format, search) live in `MainWindow.xaml.cs` and cannot be tested without
the UI. They stay on the manual checklist until Phase 2 moves them into the domain.
See `manual-regression-checklist.md`.

## Behaviours pinned on purpose (tagged `KnownBehavior`)

- Database accepts an empty name and a non-date expiry (validation is UI-only).
- Barcode uniqueness is case-sensitive while UI search is not.
- `SeedMedicines()` re-inserts demo data whenever the table is empty (`WillChange=Phase2c`).
- Deleting a medicine that has sales fails with a raw foreign-key error.

These tests document today's behaviour. Where a later phase intentionally changes one, the test is updated in the
same change and the change is listed for approval.

## Observations from this phase (not fixed; reported only)

1. `Sales.SaleDate` is written with `DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")` using the current culture. On cultures
   with a non-Gregorian default calendar (for example `ar-SA`) the year can be written in that calendar. Relevant to the
   planned Arabic localization. Not tested on a real machine; to be verified and fixed in Phase 2.
2. The SQL guard `Quantity >= @Quantity` in the stock update is defence in depth: the earlier C# check already rejects
   oversells, so removing the guard alone does not fail any test.
3. Week 6 listed forced-failure rollback and `SaleItems` row contents as unverified; both are now covered.
