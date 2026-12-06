# Manual regression checklist (UI)

Run after each phase on a Windows machine, with a **copy** of the database or a clean profile. Do not run against a
pharmacy's live database.

"Auto" means the data-layer behaviour is also covered by `PharmacyManagementSystem.Legacy.Tests`.
The UI part (messages, field behaviour) is still verified by hand.

| Week 6 case | What to check in the UI | Auto coverage |
|---|---|---|
| TC-01 Add medicine | New row appears; fields clear; success message | Round-trip test |
| TC-02 Empty fields | "Name and barcode are required." | Manual only |
| TC-03 Empty barcode | Same message | Manual only |
| TC-04 Negative price | "Enter a valid non-negative price." | DB CHECK test |
| TC-05 Negative quantity | "Enter a valid non-negative quantity." | DB CHECK test |
| TC-06 Update medicine | Selected row updates | Update test |
| TC-07 Search partial name | Grid filters, case-insensitive | Manual only |
| TC-08 Search by barcode | Matching row only | Manual only |
| TC-09 Search, no match | Empty grid | Manual only |
| TC-10 Delete medicine | Confirmation, then removal | Delete test |
| TC-11 Stock after sale / confirmation | Name, quantity, unit price, total shown; stock reduced | Stock test; text manual |
| TC-12 Insufficient stock | "Insufficient stock." and no change | Auto |
| TC-13 Zero sale quantity | Rejected; status text cleared | Auto (DB); status text manual |
| TC-14 Negative sale quantity | Rejected | Auto (DB) |
| TC-15 Sale total | Total = unit price x quantity | Auto |
| TC-16 Stock after Paracetamol sale | 98 -> 96 after selling 2 | Auto |
| TC-17 Persistence after restart | Close and reopen; stock unchanged | Auto |
| TC-18 Duplicate barcode | Rejected | Auto |
| TC-19 Clear fields | All inputs and selection cleared | Manual only |
| TC-20 Sales table persistence | Sales rows and totals present | Auto |

Smoke (Week 7 R01-R06): clone, restore, build, launch, sell 2 Paracetamol (total 54.00), restart, stock persists.
