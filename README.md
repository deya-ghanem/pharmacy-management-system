# Pharmacy Management System

A Windows desktop application developed using C#, WPF, .NET 11, and SQLite to support medicine management, medicine search, sales processing, and inventory updates.

---

## Project Information

| Item | Details |
|---|---|
| Project Title | Pharmacy Management System |
| University | ALTINBAŞ UNIVERSITY |
| Faculty | Faculty of Engineering and Architecture |
| Department | Software Engineering Department |
| Academic Year | 2026–2027 |
| Student | Deya Eddin Ghanem |
| Project Type | Graduation Project |

---

## 1. Project Overview

The Pharmacy Management System is a desktop application designed to support basic pharmacy operations, including medicine record management, medicine search, sales processing, and stock tracking.

The application uses a local SQLite database to store medicine information and sales records. When a sale is completed successfully, the corresponding medicine quantity is deducted through a database transaction.

The project focuses on implementing a functional desktop application with persistent data storage and a reproducible development environment.

## 2. Problem Statement

Pharmacy staff need a reliable way to maintain medicine records, search for medicines, process sales, and keep inventory quantities consistent.

Manual record management can make it difficult to maintain accurate stock information and retrieve medicine details efficiently.

This project addresses these basic needs through a centralized desktop application with local database storage.

## 3. Project Objectives

- Develop a Windows desktop application for pharmacy operations.
- Implement medicine record management.
- Support medicine search by name and barcode.
- Validate medicine information before saving.
- Process sales and calculate transaction totals.
- Update medicine quantities after successful sales.
- Store medicine and sales data persistently using SQLite.
- Verify the application through functional testing and reproducibility checks.

## 4. Implemented Features

### Medicine Management
- Add new medicine records.
- Update existing medicine information.
- Delete medicine records when database constraints allow.
- Display medicine information, including name, barcode, price, quantity, and expiry date.
- Search medicines by name or barcode.
- Validate required fields and numeric values.
- Prevent duplicate barcodes using a database uniqueness constraint.

### Sales Management
- Select a medicine from the available medicine records.
- Enter the required sale quantity.
- Validate the requested quantity against available stock.
- Calculate the sale total using unit price and quantity.
- Save sales and sale-item records in SQLite.
- Deduct stock after a successful sale.
- Use a database transaction to maintain consistency during sale processing.

### Data Persistence
- Store application data in a local SQLite database.
- Preserve medicine and sales records after closing and reopening the application.
- Initialize the database automatically when the application starts.

## 5. System Architecture

The current implementation follows a simple three-part application structure:

### Presentation Layer
Responsible for displaying the user interface and receiving user input.

- `MainWindow.xaml`
- `MainWindow.xaml.cs`

### Model Layer
Represents medicine data used by the application.

- `Models/Medicine.cs`

### Data Access Layer
Handles database initialization, medicine operations, sales records, and transaction processing.

- `Data/Database.cs`

### Database Structure

The SQLite database contains three main tables:

| Table | Responsibility |
|---|---|
| Medicines | Stores medicine information and stock quantities |
| Sales | Stores sale transaction records |
| SaleItems | Stores the medicine items associated with sales |

The relationship between these tables allows sales to be associated with medicine records.

**Architecture Note:** The original design proposed separate Application Services and Domain Logic layers. These are not yet implemented as separate components. Workflow coordination and validation currently remain in the WPF code-behind and database component.

See the implemented architecture diagram:

`docs/design/implemented-architecture-week8.png`

## 6. Technology Stack

| Technology | Purpose |
|---|---|
| C# | Application programming language |
| WPF | Windows desktop user interface |
| XAML | UI layout and presentation |
| .NET 11 | Application framework |
| SQLite | Local relational database |
| Microsoft.Data.Sqlite 11.0.0 | Database connectivity |
| Git | Version control |
| GitHub | Source code hosting and project documentation |
| Visual Studio | Development environment |

## 7. System Requirements

To build and run the application, the following environment is required:

- Windows operating system.
- .NET SDK compatible with `net11.0-windows`.
- .NET Windows Desktop Runtime 11.0.0.
- Git, for cloning the repository.

The project was verified using .NET SDK 11.0.100 and .NET 11.0.0 runtime.

## 8. Installation and Setup

### Step 1: Clone the Repository

```powershell
git clone https://github.com/deya-ghanem/pharmacy-management-system.git
```

### Step 2: Navigate to the Project Directory

```powershell
cd pharmacy-management-system
```

### Step 3: Restore Dependencies

```powershell
dotnet restore
```

### Step 4: Build the Application

```powershell
dotnet build
```

### Step 5: Run the Application

```powershell
dotnet run --project .\PharmacyManagementSystem\PharmacyManagementSystem.csproj
```

Alternatively, open the solution file in Visual Studio and run the WPF project.

## 9. Database Configuration

The application uses SQLite for local data storage.

The database file is created at:

```text
%LOCALAPPDATA%\PharmacyManagementSystem\pharmacy.db
```

The database is initialized when the application starts.

The application creates the required tables if they do not already exist. It also inserts sample medicine records when the Medicines table is empty.

**Important:** The current database initialization does not yet include a schema migration/versioning mechanism.

## 10. Application Usage

### Medicine Management Workflow

1. Launch the application.
2. Open the Medicine Management tab.
3. View the available medicine records.
4. Search for a medicine using its name or barcode.
5. Add, update, or delete medicine information as appropriate.

### Sales Workflow

1. Open the Sales tab.
2. Select a medicine.
3. Enter the required quantity.
4. Submit the sale.
5. Review the calculated sale total.
6. Return to Medicine Management.
7. Verify that the medicine quantity has been updated.

## 11. Testing and Verification

The application was evaluated through manual functional testing and reproducibility checks.

### Week 6 – Functional Testing

A set of 20 functional test cases was documented to evaluate medicine management, input validation, sales processing, and database behavior.

The individual test results and evidence are documented in the Week 6 testing materials.

### Week 7 – Reproducibility Testing

The following checks were performed using a fresh repository clone:

| Test ID | Verification Activity | Result |
|---|---|---|
| R01 | Clone the GitHub repository | PASS |
| R02 | Restore project dependencies | PASS |
| R03 | Inspect project and solution configuration | PASS |
| R04 | Build the application | PASS |
| R05 | Run the main sales workflow | PASS |
| R06 | Restart the application and verify data persistence | PASS |

### Main Sales Verification

A sale was performed using the following example:

- Medicine: Paracetamol
- Quantity: 2
- Unit Price: 27.00
- Sale Total: 54.00
- Stock Before Sale: 98
- Stock After Sale: 96

After restarting the application, the updated stock quantity remained 96.

This confirmed that the tested sale workflow updated the database and preserved the stock change after restart.

**Testing Scope:** The documented reproducibility checks were manually executed. They do not represent a comprehensive automated unit-test suite or a performance benchmark.

## 12. Screenshots and Technical Evidence

Application screenshots and reproducibility evidence are available in the repository documentation.

Relevant Week 7 evidence includes:

- Application launch.
- Sales interface.
- Successful sale confirmation.
- Updated medicine stock.
- Data persistence after application restart.

Evidence directory:

`PharmacyManagementSystem/PharmacyManagementSystem/docs/Week7/evidence/Week7_Evidence/`

## 13. Known Limitations

The current version provides the core medicine-management and sales workflows, but several features remain outside the implemented scope.

- No user authentication or role-based access control.
- No supplier or purchase management.
- No customer or patient management.
- No multi-item shopping cart.
- No sales history interface or receipt generation.
- No low-stock or expiry notification system.
- No reporting dashboard or analytics module.
- No backup and restore interface.
- No stock movement history.
- No separate Application Services or Domain Logic layers.
- No automated unit-test suite.
- No verified large-scale performance benchmark.

Some database operations, such as deleting a medicine that is already referenced by a sale, are restricted by foreign-key constraints.

## 14. Future Improvements

Potential future development includes:

- Refactoring the application into clearer architectural layers.
- Adding automated tests.
- Introducing database schema versioning and migrations.
- Implementing multi-item sales.
- Adding sales history and receipt generation.
- Implementing low-stock and expiry alerts.
- Adding supplier and purchase management.
- Introducing user accounts and role-based permissions.
- Developing reporting and analytics features.
- Implementing database backup and restore functionality.

These items are planned improvements and are not presented as completed functionality.

## 15. Repository Structure

The main project files are organized around the following components:

```text
PharmacyManagementSystem/
│
├── PharmacyManagementSystem/
│   ├── Data/
│   │   └── Database.cs
│   │
│   ├── Models/
│   │   └── Medicine.cs
│   │
│   ├── MainWindow.xaml
│   ├── MainWindow.xaml.cs
│   ├── App.xaml
│   └── PharmacyManagementSystem.csproj
│
├── docs/
│   ├── Week6/
│   ├── Week7/
│   └── design/
│
└── README.md
```

This is a simplified overview of the main project components and documentation.

## 16. Author

**Deya Eddin Ghanem**

Software Engineering Department  
Faculty of Engineering and Architecture  
ALTINBAŞ UNIVERSITY

Academic Year: 2026–2027

## 17. Repository

GitHub Repository:

https://github.com/deya-ghanem/pharmacy-management-system

---

*Pharmacy Management System – Graduation Project, 2026–2027.*
