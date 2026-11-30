# Development Stage 4 — Testing and Correction

**Project:** Pharmacy Management System  
**Student:** Deya Ghanem  
**Student ID:** 220513098  
**Academic year:** 2026–2027  
**Repository:** https://github.com/deya-ghanem/pharmacy-management-system

## 1. Objective
Week 6 focused on validating the implemented medicine-management, search, sales, inventory, and SQLite persistence workflows through repeatable manual tests.

## 2. Testing methods and rationale
- **Manual UI functional testing:** verifies medicine creation, update, deletion, search, clearing fields, and sales through the actual WPF interface.
- **Negative testing:** verifies rejection of missing required data, negative medicine values, zero/negative sale quantities, insufficient stock, and duplicate barcodes.
- **Integration testing:** verifies that the WPF sales workflow writes to SQLite and updates medicine stock.
- **Persistence testing:** verifies that medicine data remains available after application restart and that sales records remain stored in SQLite.

These methods fit the current Windows desktop application and local SQLite architecture. No external service, hardware, sensor, or machine-learning testing is in the current project scope.

## 3. Week 6 test results
All 20 test cases in `Week6_Test_Results.xlsx` were executed during the current Week 6 testing session and have screenshot evidence in `evidence/`.

Key verified outcomes:
- Medicine creation, required-field validation, empty-barcode validation, and negative medicine price/quantity validation passed.
- Medicine update, partial-name search, barcode search, no-result search, deletion, and Clear Fields passed.
- Valid sales displayed medicine name, quantity, unit price, and total. Amoxicillin sale totals of 90.00 and 135.00 and Paracetamol total of 54.00 were displayed in the application.
- Stock changes were verified: Amoxicillin quantity reached 45 after two sales (2 and 3 units); Paracetamol quantity reached 98 after a sale of 2 units.
- Sale attempts exceeding stock, with zero quantity, and with negative quantity were rejected.
- Medicine data remained available after application restart.
- Duplicate barcode insertion was rejected by SQLite's UNIQUE constraint.
- The SQLite `Sales` table contained five persisted sale records; the latest three totals matched the three recent sale operations (90, 135, and 54).

## 4. Problems, diagnosis, and correction
Two UI observations remain documented:
- **TC-13 and TC-14:** invalid sale quantities were correctly rejected, but the status area continued to show the previous "Sale failed: Insufficient stock." message. The validation result itself passed. The recommended correction is to clear `txtSaleStatus.Text` at the beginning of each sale attempt, then retest both cases. This correction has not been claimed as completed.
- The sales confirmation now displays medicine name, quantity, unit price, and total. This was implemented in `BtnCreateSale_Click` and verified by the TC-11 and TC-15 screenshots. No separate source-control commit hash is asserted.

## 5. Validation limits
TC-20 verifies persisted rows and totals in the SQLite `Sales` table. The `SaleItems` table structure and insert operation are present in `Database.CreateSale`, but its row-level contents were not separately captured as screenshot evidence. The 5,000-record / 2-second search performance target and forced database-failure rollback scenario were not benchmarked in this test session. No performance claim is made for these requirements.

## 6. Evidence and repository status
Screenshots are stored in `docs/Week6/evidence/`. The complete register is `docs/Week6/Week6_Test_Results.xlsx`. The PDF and this stage record were prepared locally. **The updated files have not been pushed to GitHub by this workflow**, and no new commit hash is claimed.

Repository: https://github.com/deya-ghanem/pharmacy-management-system

## 7. Next step
Week 7 should focus on reproducibility, installation, and integration: document prerequisites, database initialization, application startup, a repeatable test procedure, and validation on a clean environment.
