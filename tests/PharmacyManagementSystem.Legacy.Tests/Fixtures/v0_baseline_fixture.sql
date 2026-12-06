-- v0 baseline fixture: the database schema created by the Week 7 application
-- (Data/Database.cs, Initialize()) filled with SYNTHETIC data only.
-- This file is the source of truth for v0_baseline_fixture.db. Never put real
-- pharmacy data here. Tests copy the .db to a temp folder and never modify it.
--
-- Data mirrors the Week 7 evidence: Paracetamol priced 27.00, stock 98 after
-- one earlier sale of 2 units (100 -> 98), total 54.00.

CREATE TABLE IF NOT EXISTS Medicines (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Barcode TEXT NOT NULL UNIQUE,
    Price REAL NOT NULL CHECK(Price >= 0),
    Quantity INTEGER NOT NULL CHECK(Quantity >= 0),
    ExpiryDate TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Sales (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    SaleDate TEXT NOT NULL,
    Total REAL NOT NULL
);

CREATE TABLE IF NOT EXISTS SaleItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    SaleId INTEGER NOT NULL,
    MedicineId INTEGER NOT NULL,
    Quantity INTEGER NOT NULL,
    UnitPrice REAL NOT NULL,
    FOREIGN KEY(SaleId) REFERENCES Sales(Id),
    FOREIGN KEY(MedicineId) REFERENCES Medicines(Id)
);

INSERT INTO Medicines (Id, Name, Barcode, Price, Quantity, ExpiryDate) VALUES
    (1, 'Paracetamol', '100001', 27.0, 98, '2027-06-15'),
    (2, 'Amoxicillin', '100002', 45.0, 50, '2027-09-20'),
    (3, 'Ibuprofen',   '100003', 30.0, 75, '2028-01-10'),
    (4, 'Vitamin C',   '100004', 12.5, 40, '2028-03-01');

INSERT INTO Sales (Id, SaleDate, Total) VALUES (1, '2026-11-30 22:15:00', 54.0);

INSERT INTO SaleItems (Id, SaleId, MedicineId, Quantity, UnitPrice) VALUES (1, 1, 1, 2, 27.0);
