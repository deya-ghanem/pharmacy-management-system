# Pharmacy Management System

## 1. Project Description

The Pharmacy Management System is a Windows desktop application developed to help pharmacies manage their daily operations through one organized and user-friendly system.

The application supports medicine management, inventory control, and sales operations. It allows pharmacy employees to search for medicines, view their details, manage stock, and complete sales while keeping the data stored locally in an SQLite database.

## 2. Project Objectives

The main objective is to develop a reliable, organized, and easy-to-use pharmacy management system that brings essential pharmacy operations together in one application.

The project focuses on:

- Simplifying medicine and inventory management.
- Supporting efficient medicine searches.
- Processing sales and updating stock automatically.
- Maintaining consistent data through SQLite transactions.
- Providing a foundation for future pharmacy management features.

## 3. Target Users

The intended users are:

- Pharmacists
- Pharmacy Employees
- Administrators

User authentication and role-based permissions are planned for a future development stage.

## 4. Selected Technologies

| Component | Technology |
|---|---|
| Platform | Windows Desktop |
| Programming Language | C# |
| GUI Framework | WPF |
| Target Framework | .NET 11 (`net11.0-windows`) |
| Database | SQLite |
| Data Provider | Microsoft.Data.Sqlite 11.0.0 |
| Version Control | Git and GitHub |
| IDE | Visual Studio 2022 or later |

## 5. Implemented Features

### 5.1 Medicine Management

- Add new medicine records.
- Update existing medicine records.
- Delete medicine records.
- Search medicines by name or barcode.
- Display medicine details, including price, quantity, and expiry date.
- Validate medicine input fields.
- Prevent duplicate barcodes through a database uniqueness constraint.
- Clear input fields and selected records.

### 5.2 Sales Management

- Select a medicine from the available inventory.
- Enter the required sale quantity.
- Calculate the total sale price automatically.
- Save sales and sale-item records in SQLite.
- Display sale confirmation and transaction details.
- Reject invalid quantities.
- Prevent sales exceeding available stock.

### 5.3 Inventory Management

- Update medicine stock automatically after successful sales.
- Maintain stock quantities in the SQLite database.
- Preserve inventory changes after application restart.
- Use database transactions to maintain consistency during the sales workflow.

## 6. Project Scope

### In Scope

- Windows desktop application.
- Medicine search and information management.
- Medicine CRUD operations.
- Sales processing.
- Inventory updates.
- SQLite data persistence.
- Basic input validation and error handling.

### Planned Features

The following features remain part of the future development scope:

- User authentication and role-based permissions.
- Supplier management.
- Customer or patient management.
- Purchase management.
- Low-stock and expiry alerts.
- Sales and inventory reports.
- Backup and restore functionality.
- Additional performance and usability evaluation.

### Out of Scope

- AI-based demand forecasting.
- Online pharmacy and e-commerce functionality.
- External healthcare system integrations.
- Cross-platform support in the initial version.

## 7. System Architecture

The current implementation consists of the following components:

- **Presentation Layer:** WPF interface implemented in `MainWindow.xaml`.
- **UI Coordination:** `MainWindow.xaml.cs` handles interface events, user input, and coordination of application operations.
- **Medicine Model:** `Models/Medicine.cs` represents medicine records.
- **Data Access Layer:** `Data/Database.cs` handles SQLite initialization, medicine CRUD operations, and sales persistence.
- **Database:** SQLite stores medicine records, sales, and sale items.

The current implementation does not yet contain separate Application Services or Domain Logic layers. Some validation and workflow coordination remain in the window code-behind and database component. These layers may be introduced in a future refactoring stage.

### Sales Transaction Workflow

The sales workflow uses an SQLite database transaction to:

1. Validate the requested sale quantity.
2. Check medicine stock availability.
3. Insert the sale record.
4. Insert the corresponding sale-item record.
5. Update the medicine quantity.
6. Commit the transaction.

If an operation fails, the transaction is rolled back to prevent inconsistent inventory data.

## 8. Development Progress

The project has progressed through the following development stages.

### Week 3 — Initial System Design

- Defined the project scope and requirements.
- Prepared the initial architecture and technical design.
- Documented technical decisions and component interfaces.
- Prepared the initial sale workflow design.

### Week 4 — Database Integration and Medicine Search

- Integrated SQLite into the application.
- Implemented medicine search by name and barcode.
- Connected the medicine interface to the database.

### Week 5 — Core Application Development

- Implemented medicine management operations.
- Added medicine creation, updating, and deletion.
- Integrated the sales workflow with SQLite.
- Implemented automatic inventory updates after successful sales.
- Separated the Medicine model into its own module.
- Organized database operations in the Database class.
- Added input validation and error handling.

### Week 6 — System Testing and Validation

- Prepared and executed 20 functional test cases.
- Tested medicine management operations.
- Tested sales and inventory workflows.
- Tested input validation and error handling.
- Tested duplicate barcode rejection.
- Tested the Clear Fields functionality.
- Inspected SQLite sales records and stored transaction data.
- Recorded test results and documented observed issues and corrections.

The test records are documented in the Week 6 testing workbook.

### Week 7 — System Integration and Reproducibility

- Documented the integration between the WPF interface, application components, and SQLite database.
- Prepared dependency documentation.
- Prepared the installation and execution guide.
- Verified the project configuration and required .NET environment.
- Cloned the project from its GitHub repository into a fresh directory.
- Successfully restored NuGet dependencies.
- Successfully built the cloned project.
- Successfully launched the application from the cloned repository.
- Executed a medicine sale using the cloned application.
- Verified the calculated sale total and automatic stock update.
- Restarted the application and verified that the updated stock quantity persisted in SQLite.

### Week 7 Reproducibility Test Results

| Test ID | Test Description | Result |
|---|---|---|
| R01 | Clone Repository | PASS |
| R02 | Install Dependencies | PASS |
| R03 | Configure Project | PASS |
| R04 | Build Project | PASS |
| R05 | Run Main Use Case | PASS |
| R06 | Verify Data Persistence After Restart | PASS |

**Demonstrated main use case:**

- Medicine: Paracetamol
- Initial quantity: 98
- Sale quantity: 2
- Unit price: 27.00
- Sale total: 54.00
- Quantity after sale: 96
- Quantity after application restart: 96

These results confirm that the cloned application can be restored, built, executed, and used to perform the demonstrated sales workflow while preserving the inventory update.

The reproducibility tests were performed manually on a Windows environment.

## 9. Environment and Dependencies

The project targets:

- Windows Desktop.
- .NET 11 SDK.
- .NET 11 Windows Desktop Runtime.
- Microsoft.Data.Sqlite 11.0.0.

The project configuration is defined in:

`PharmacyManagementSystem/PharmacyManagementSystem.csproj`

The verified development environment included:

- .NET SDK 9.0.321
- .NET SDK 11.0.100
- Microsoft.NETCore.App 11.0.0
- Microsoft.WindowsDesktop.App 11.0.0

The .NET 11 SDK and Windows Desktop Runtime were available during the Week 7 reproducibility test.

## 10. Database Design

The application uses SQLite for local data storage.

The current database contains the following main tables:

- `Medicines`
- `Sales`
- `SaleItems`

The database is initialized automatically when the application starts.

The database file is stored at:

`%LOCALAPPDATA%/PharmacyManagementSystem/pharmacy.db`

Sample medicine records are inserted automatically when the Medicines table is empty.

## 11. Installation and Launch Instructions

### Requirements

- Windows operating system.
- Compatible .NET SDK and Windows Desktop Runtime.
- Git.
- NuGet package restore support.

### Clone the Repository

```bash
git clone https://github.com/deya-ghanem/pharmacy-management-system.git
```

### Navigate to the Project Directory

```bash
cd pharmacy-management-system
```

### Restore Dependencies

```bash
dotnet restore
```

### Build the Project

```bash
dotnet build
```

### Run the Application

```bash
dotnet run --project ./PharmacyManagementSystem/PharmacyManagementSystem.csproj
```

Alternatively, open `PharmacyManagementSystem.slnx` in a compatible version of Visual Studio, allow NuGet package restoration, and run the application.

## 12. Testing and Validation

Testing activities have been performed in multiple development stages.

### Week 6

Functional testing covered 20 test cases involving the main application features, validation behavior, and database operations.

### Week 7

Reproducibility testing covered:

- Repository cloning.
- Dependency restoration.
- Project configuration.
- Successful compilation.
- Application execution.
- Main sales workflow.
- Data persistence after restarting the application.

The documented results represent the tests actually performed. The project does not currently claim a comprehensive automated unit or integration test suite.

## 13. Documentation Structure

The project documentation includes:

- `docs/design/` — Architecture and technical design documents.
- `docs/weekly-progress/` — Weekly development progress records.
- `docs/Week5/` — Week 5 development documentation.
- `docs/Week6/` — Week 6 testing documentation and records.
- `docs/Week7/` — Week 7 integration, dependencies, installation, and reproducibility documentation.

## 14. Current Project Status

The Pharmacy Management System has progressed from an initial medicine-search prototype into a working Windows desktop application with medicine management, sales processing, and SQLite inventory updates.

The core workflows have been implemented and manually tested. Week 6 functional testing and Week 7 reproducibility testing have been completed for the documented test cases.

Future development will focus on expanding pharmacy operations, improving the application architecture, and implementing additional management and reporting features.

## 15. Future Improvements

Potential future improvements include:

- Authentication and role-based access control.
- Supplier and customer management.
- Purchase and stock replenishment workflows.
- Low-stock and expiry notifications.
- Advanced sales and inventory reporting.
- Database backup and restore.
- Improved separation of application services and business logic.
- Automated unit and integration testing.
- Performance and usability evaluation.

---

**Project:** Pharmacy Management System  
**Platform:** Windows Desktop  
**Language:** C#  
**Framework:** WPF / .NET 11  
**Database:** SQLite  
**Repository:** https://github.com/deya-ghanem/pharmacy-management-system
