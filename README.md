<<<<<<< HEAD
﻿# FleetFlow – Vehicle Rental and Logistics Management System
=======
# FleetFlow – Vehicle Rental and Logistics Management System
>>>>>>> origin/master

## 1. Project Overview

FleetFlow is a console-based Vehicle Rental and Logistics Management System developed using C#, .NET 10 and Microsoft SQL Server.

The application helps manage vehicle rentals, customers, branches, maintenance activities and invoices through a menu-driven interface.

It follows a layered architecture to separate business logic, database operations, entities and user interaction.

## 2. Technologies Used

| Technology | Purpose |
|---|---|
| C# 14 | Application development |
| .NET 10 | Application framework |
| Microsoft SQL Server | Database management |
| ADO.NET | Database connectivity and operations |
| Microsoft.Data.SqlClient | SQL Server connectivity |
| NUnit | Unit testing |
| Moq | Mocking repository dependencies |
| Visual Studio 2026 | Development environment |
| Git | Version control |

## 3. Main Features

### Vehicle Management
- Add new vehicles, including Cars and Vans.
- View vehicle details by ID.
- View all vehicles.
- Update vehicle information.
- Delete vehicles.
- Mark vehicles as unavailable.
- Record vehicle mileage.
- Calculate daily rental rates based on vehicle category.
- Assign vehicles to branches.

### Branch Management
- Add new branches.
- View branch details.
- View all branches.
- Update branch information.
- Delete branches when no vehicles are assigned.
- View available vehicles at a branch.
- Transfer vehicles between branches.

### Customer Management
- Register customers.
- View customer details.
- View all customers.
- Update customer information.
- Delete customers.
- Validate driving license numbers.
- Prevent duplicate license numbers.

### Rental Management
- Create vehicle rentals.
- View rental details.
- View all rentals.
- Update rental information.
- Delete rentals.
- Close rentals.
- Check overdue rentals.
- Calculate late fees.

### Maintenance Management
- Record vehicle maintenance.
- View maintenance records.
- Track vehicle mileage.
- Identify vehicles due for maintenance.
- Prevent rental of vehicles with overdue maintenance.

### Invoice Management
- Generate invoices for rentals.
- View invoice details.
- View all invoices.
- Calculate rental charges.
- Calculate late fees.
- Calculate the final invoice amount.

### Reports and Analytics

FleetFlow provides the following reports:

1. Most Rented Vehicles
2. Overdue Rentals
3. Monthly Revenue by Branch
4. Average Rental Duration by Category
5. Vehicles Due for Maintenance
6. Top Spending Customers

### Additional Features
- Custom exception handling.
- Repository-based database operations.
- Parameterized SQL queries.
- Input validation.
- Rental and vehicle status management.
- Concurrency-related operations.
- Database-generated identity values.

## 4. Project Architecture

FleetFlow follows a layered architecture.

| Layer | Responsibility |
|---|---|
| Entities | Represents application objects such as Vehicle, Customer and Rental. |
| DAO / Repositories | Handles database operations. |
| Services | Implements business rules and validation. |
| Interfaces | Defines contracts for services and repositories. |
| Exceptions | Contains custom application exceptions. |
| Util | Provides utility and database configuration functionality. |
| Main / Modules | Handles console menus and user interaction. |
| Reports | Generates reports and analytics. |
| Tests | Contains NUnit unit tests. |

### Architecture Flow

```text
              User
               |
               v
       Console Application
               |
               v
          Main Modules
               |
               v
         Service Layer
               |
               v
       Repository Interfaces
               |
               v
       Repository Classes
               |
               v
        SQL Server Database
```

The service layer contains business logic, while repository classes handle database access.

Repository interfaces allow services to be tested independently using mocked dependencies.

## 5. Main Entities

FleetFlow contains the following primary entities:

| Entity | Description |
|---|---|
| Vehicle | Stores vehicle information and rental status. |
| Car | Represents a car with seating capacity and daily rate calculation. |
| Van | Represents a van with cargo volume and daily rate calculation. |
| Branch | Stores branch name and location details. |
| Customer | Stores customer details and driving license information. |
| Rental | Stores vehicle rental and return information. |
| MaintenanceLog | Stores vehicle maintenance history. |
| Invoice | Stores rental charges and late fees. |

### Vehicle Inheritance

Vehicle is an abstract base class.

Car and Van inherit from Vehicle and implement their own daily rate calculations.

## 6. Database Design

**Database Name:** `FleetFlowDB`

**Database:** Microsoft SQL Server

The database contains six main tables:

| Table | Purpose |
|---|---|
| Vehicle | Stores vehicle information. |
| Branch | Stores branch information. |
| Customer | Stores customer information. |
| Rental | Stores rental transactions. |
| MaintenanceLog | Stores vehicle maintenance history. |
| Invoice | Stores invoice information. |

### Database Relationships

- Each vehicle can be assigned to a branch.
- A rental references a vehicle.
- A rental references a customer.
- A maintenance log references a vehicle.
- An invoice references a rental.

The database uses primary keys, foreign keys, identity columns and unique constraints to maintain data integrity.

## 7. Business Rules and Validations

FleetFlow implements the following business rules:

1. A vehicle must be Available before a rental can be created.
2. Expected return date must be after the rental start date.
3. Customers with unresolved overdue rentals cannot create new rentals.
4. Duplicate driving license numbers are not allowed.
5. Vehicle mileage cannot be decreased.
6. Vehicles with overdue maintenance cannot be rented.
7. Vehicles with open rentals cannot be transferred between branches.
8. A branch containing assigned vehicles cannot be deleted.
9. New database-generated entity IDs must be zero before insertion.
10. Late fees are calculated when applicable.
11. Invoice totals include rental charges and late fees.

## 8. Custom Exception Handling

FleetFlow uses custom exceptions to handle business rule violations.

Examples include:

- `VehicleNotFoundException`
- `VehicleUnavailableException`
- `InvalidRentalPeriodException`
- `OverdueRentalException`
- `InvalidLicenseException`
- `MaintenanceOverdueException`
- `BranchTransferException`

These exceptions help provide meaningful error messages when an operation violates a business rule.

## 9. Project Folder Structure

The project follows this general organization:

```text
FleetFlow/
│
├── Entities/
│   ├── Vehicle.cs
│   ├── Car.cs
│   ├── Van.cs
│   ├── Branch.cs
│   ├── Customer.cs
│   ├── Rental.cs
│   ├── MaintenanceLog.cs
│   └── Invoice.cs
│
├── DAO/
│   ├── Interfaces/
<<<<<<< HEAD
|   |   ├── IVehicleRepository.cs
|   |   ├── IBranchRepository.cs
|   |   ├── ICustomerRepository.cs
|   |   ├── IRentalRepository.cs
|   |   ├── IMaintenanceRepository.cs
|   |   └── IInvoiceRepository.cs
│   └── Implementations/
|       ├── VehicleRepository.cs
|       ├── BranchRepository.cs
|       ├── CustomerRepository.cs
|       ├── RentalRepository.cs
|       ├── MaintenanceRepository.cs
|       └── InvoiceRepository.cs
│
├── Exceptions/
|   ├── VehicleNotFoundException.cs
|   ├── VehicleUnavailableException.cs
|   ├── InvalidRentalPeriodException.cs
|   ├── OverdueRentalException.cs
|   ├── InvalidLicenseException.cs
|   ├── MaintenanceOverdueException.cs
|   └── BranchTransferException.cs
│
├── Services/
|   ├── Implementations/
|   |   ├── BranchService.cs
|	|   ├── CustomerService.cs
|   |   ├── InvoiceService.cs
|   |   ├── MaintenanceService.cs
|   |   ├── RentalService.cs
|   |   ├── ReportService.cs
|   |   └──FleetConcurrencyService.cs
|   └── Interfaces/
|       ├── IBranchService.cs
|       ├── ICustomerService.cs
|       ├── IInvoiceService.cs
|       ├── IMaintenanceService.cs
|       ├── IRentalService.cs
|       ├── IReportService.cs
|       └── IFleetConcurrencyService.cs
|
├── Util/
│   ├── DBConnection.cs
│   └── PropertyUtil.cs
=======
│   ├── RepositoryInterfaces/
│   ├── Repositories/
│   └── Services/
│
├── Exceptions/
│
├── Util/
>>>>>>> origin/master
│
├── Reports/
│   └── ReportGenerator.cs
│
<<<<<<< HEAD
├── Modules/
=======
├── Main/
>>>>>>> origin/master
│   ├── MainModule.cs
│   ├── VehicleModule.cs
│   ├── BranchModule.cs
│   ├── CustomerModule.cs
│   ├── RentalModule.cs
│   ├── MaintenanceModule.cs
│   ├── InvoiceModule.cs
<<<<<<< HEAD
│   ├── ReportModule.cs
|   ├── ConcurrencyModule.cs
|   └── DomainOperationsModule.cs
=======
│   └── ReportModule.cs
>>>>>>> origin/master
│
├── Database/
│   └── FleetFlowDB.sql
│
├── settings.properties
├── Program.cs
└── FleetFlow.csproj

FleetFlow.Tests/
│
├── VehicleServiceTests.cs
├── RentalServiceTests.cs
├── CustomerServiceTests.cs
├── BranchServiceTests.cs
└── ReportGeneratorTests.cs
```

*The structure above represents the main project organization. Individual filenames and folders should match the actual solution.*

## 10. Installation and Setup

### Prerequisites

Install the following software:

- Visual Studio 2026
- .NET 10 SDK
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- Git

### Step 1: Clone the Repository

```bash
git clone <your-repository-url>
```

Navigate to the project directory:

```bash
cd FleetFlow
```

### Step 2: Create the Database

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Open the `FleetFlowDB.sql` database script.
4. Execute the script.
5. Verify that the `FleetFlowDB` database and its tables have been created.

### Step 3: Configure Database Connection

Open `settings.properties` and configure the SQL Server connection details.

Example configuration:

```properties
hostname=localhost
database=FleetFlowDB
username=your_username
password=your_password
port=1433
```

Use the actual server name, authentication details and port configured on your system.

Do not commit real database credentials to a public repository.

### Step 4: Open the Project

1. Open Visual Studio.
2. Select the FleetFlow solution.
3. Restore NuGet packages.
4. Verify the database configuration.
5. Build the solution.

### Step 5: Run the Application

Run the `FleetFlow` console project.

Alternatively, use the terminal:

```bash
dotnet restore
dotnet build
dotnet run --project FleetFlow.csproj
```

The application displays the main menu in the console.

## 11. Unit Testing

FleetFlow uses NUnit and Moq for service-layer unit testing.

The tests are implemented without requiring a real database connection.

### Testing Frameworks

| Package | Purpose |
|---|---|
| NUnit | Test framework |
| NUnit3TestAdapter | Visual Studio Test Explorer integration |
| Microsoft.NET.Test.Sdk | Test execution |
| Moq | Mock repository dependencies |

### Test Project Structure

```text
FleetFlow.Tests/
│
├── VehicleServiceTests.cs
├── RentalServiceTests.cs
├── CustomerServiceTests.cs
├── BranchServiceTests.cs
└── ReportGeneratorTests.cs
```

### Test Coverage

| Test Case | Scenario |
|---|---|
| TC01 | Rental of an unavailable vehicle |
| TC02 | Invalid rental period |
| TC03 | Customer with an unresolved overdue rental |
| TC04 | Duplicate or blank customer license |
| TC05 | Vehicle with overdue maintenance |
| TC06 | Recording lower vehicle mileage |
| TC07 | Transferring a vehicle with an open rental |
| TC08 | Looking up a nonexistent vehicle |
| TC09 | Analytics reports with normal and empty data |
| TC10 | Successful rental creation |

Additional tests cover successful vehicle transfer and mileage boundary validation.

### Running Unit Tests

From the solution directory:

```bash
dotnet test
```

Alternatively:

1. Open Visual Studio.
2. Open Test Explorer.
3. Select Run All.

**Latest test execution result:**

- Total test cases: 22
- Passed: 22
- Failed: 0

The test suite includes positive tests, negative tests, exception assertions, repository interaction verification and parameterized boundary testing.

## 12. Reports

The `ReportGenerator` class performs analytics using application data.

The reports include:

- Most rented vehicles based on rental frequency.
- Overdue rentals based on expected return dates.
- Monthly revenue grouped by branch.
- Average rental duration grouped by vehicle category.
- Vehicles due for maintenance based on mileage thresholds.
- Top spending customers based on invoice totals.

## 13. Version Control

Git is used for source code version control.

Recommended commands:

```bash
git add .
git commit -m "Complete FleetFlow implementation and NUnit tests"
git push
```

Do not commit passwords, database credentials or other sensitive configuration values.

## 14. Conclusion

FleetFlow demonstrates the development of a layered, database-driven vehicle rental management application using C# and .NET.

The project brings together object-oriented programming, SQL Server database integration, repository and service layers, exception handling, reporting, and NUnit-based unit testing.

<<<<<<< HEAD
It provides a practical implementation of vehicle rental and logistics management operations with business validations and automated testing.
=======
It provides a practical implementation of vehicle rental and logistics management operations with business validations and automated testing.
>>>>>>> origin/master
