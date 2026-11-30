# Week 6 — Testing and Validation

This folder contains the Week 6 testing record for the Pharmacy Management System.

## Files
- `Week6_Test_Results.xlsx` — 20 test cases with inputs, expected results, actual results, statuses, and evidence references.
- `Development_Stage_4.md` — Testing and Correction stage record.
- `evidence/` — screenshots captured during the Week 6 test session.

## Testing approach
Manual UI functional testing, negative testing, integration testing, and persistence testing were selected for the current C# WPF desktop application with SQLite storage.

## Results
All 20 listed test cases were executed and have screenshot evidence. TC-13 and TC-14 passed their input-validation objectives but also reveal a stale status-message UI observation. TC-20 verifies persisted records and totals in the SQLite `Sales` table; row-level `SaleItems` verification was not separately captured.

## Limitations
The 5,000-record / 2-second search target and forced database-failure rollback were not benchmarked. No performance result is claimed.

## Repository
https://github.com/deya-ghanem/pharmacy-management-system

The files in this package are prepared locally; the GitHub repository has not been updated by this workflow.
