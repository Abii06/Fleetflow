# FleetFlow – Step 1: Problem Framing

## 1. Project Overview

**Project Name:** FleetFlow – Vehicle Rental and Logistics Management System  
**Company:** Continental Fleet Solutions  
**Application Type:** Console-Based Application  
**Technology:** C# (.NET) and SQL Server

FleetFlow is a centralized vehicle rental and logistics management system designed to manage vehicles, branches, customers, rentals, maintenance records and invoices.

The system aims to replace separate branch-level spreadsheets with a centralized database-driven application that provides better visibility, data consistency and operational efficiency.

---

## 2. Problem Statement

Continental Fleet Solutions operates multiple vehicle rental branches and manages cars, vans and light trucks across its network.

Currently, vehicle information, customer details, rental agreements, maintenance schedules and invoices are maintained using separate branch-level spreadsheets.

This decentralized approach creates difficulties in:

- Tracking vehicle availability across branches.
- Identifying overdue rentals and calculating late fees.
- Managing vehicle maintenance schedules.
- Maintaining accurate rental and customer information.
- Generating branch-wise revenue and fleet utilization reports.

FleetFlow aims to solve these problems by developing a centralized, console-based vehicle rental management application using C# and SQL Server.

### Project Objectives

1. Centralize vehicle and branch information.
2. Manage customer registrations and rental transactions.
3. Track vehicle availability across branches.
4. Identify overdue rentals and calculate late fees.
5. Maintain vehicle maintenance records.
6. Generate invoices and business reports.
7. Ensure data integrity and prevent invalid operations.

---

## 3. Entity Identification

An entity represents a real-world object about which the application stores information.

FleetFlow consists of six primary database entities.

| Entity | Description | Primary Key |
|---|---|---|
| Vehicle | Stores vehicle information | VehicleID |
| Branche | Stores branch information | BranchID |
| Customer | Stores customer details | CustomerID |
| Rental | Stores rental transactions | RentalID |
| MaintenanceLog | Stores vehicle maintenance records | LogID |
| Invoice | Stores rental billing information | InvoiceID |

### 3.1 Entity Attributes

**1. Vehicle**
- VehicleID
- PlateNumber
- Category
- Make
- Model
- Mileage
- BranchID
- Status

**2. Branche**
- BranchID
- BranchName
- City

**3. Customer**
- CustomerID
- FirstName
- LastName
- LicenseNumber
- Phone

**4. Rental**
- RentalID
- VehicleID
- CustomerID
- StartDate
- ExpectedReturnDate
- ActualReturnDate
- DailyRate

**5. MaintenanceLog**
- LogID
- VehicleID
- ServiceDate
- Description
- Cost

**6. Invoice**
- InvoiceID
- RentalID
- TotalAmount
- LateFee
- IssuedDate

---

## 4. Entity Relationships

The system contains the following relationships:

| Relationship | Cardinality | Description |
|---|---|---|
| Vehicle – Rental | One-to-Many | One vehicle can have multiple rental records. |
| Customer – Rental | One-to-Many | One customer can have multiple rentals. |
| Vehicle – MaintenanceLog | One-to-Many | One vehicle can have multiple maintenance records. |
| Rental – Invoice | One-to-Many | One rental can have multiple invoices. |
| Branche – Vehicle | One-to-Many | One branch can manage multiple vehicles. |

### Foreign Key Relationships

- Rental.VehicleID references Vehicle.VehicleID.
- Rental.CustomerID references Customer.CustomerID.
- MaintenanceLog.VehicleID references Vehicle.VehicleID.
- Invoice.RentalID references Rental.RentalID.
- Vehicle.BranchID references Branche.BranchID.

Note: The Branch–Vehicle foreign key is a logical relationship based on the BranchID attribute and should be confirmed with the trainer because the case study does not explicitly list this constraint.

---

## 5. Functional Requirements

Functional requirements describe the operations the application must perform.

| Module | Functional Requirements |
|---|---|
| Vehicle Management | Add, view, update, delete and search vehicles. |
| Branch Management | Add, view, update and delete branches. |
| Customer Management | Register, view, update and delete customers. |
| Rental Management | Create, view, update and close rentals. |
| Maintenance Management | Record and manage vehicle maintenance. |
| Invoice Management | Generate, view and manage invoices. |
| Fleet Reporting | Generate rental, revenue and maintenance reports. |
| Concurrency | Perform independent fleet operations concurrently. |

### Key Business Functionalities

1. Centralized vehicle availability tracking.
2. Automated overdue rental detection.
3. Late-fee calculation.
4. Mileage- and time-based maintenance scheduling.
5. Branch-wise and vehicle-category-wise fleet reporting.

---

## 6. Business Rules

Business rules define the conditions that must be followed while performing application operations.

| ID | Business Rule |
|---|---|
| BR01 | A vehicle cannot be rented if its status is not Available. |
| BR02 | ExpectedReturnDate must be later than StartDate. |
| BR03 | A customer with an unresolved overdue rental cannot start a new rental. |
| BR04 | A customer's driving license number must be unique and valid. |
| BR05 | A vehicle cannot be rented if it is overdue for scheduled maintenance. |
| BR06 | Vehicle mileage can only increase and must never decrease. |
| BR07 | A vehicle cannot be transferred while it has an open rental. |
| BR08 | Maintenance cost must be non-negative. |
| BR09 | A vehicle must belong to a valid branch. |

These rules will later be implemented through C# validation, database constraints and custom exceptions.

---

## 7. Non-Functional Requirements

| Requirement | Description |
|---|---|
| Reliability | The application should perform operations consistently. |
| Data Integrity | Primary keys, foreign keys and constraints must maintain valid data. |
| Security | Database credentials should not be hardcoded. |
| Performance | Searching and reporting should be efficient. |
| Maintainability | The application should follow layered architecture and OOP principles. |
| Consistency | Related database operations should be handled using transactions. |

---

## 8. Project Scope

### Included in the Project

- Vehicle management.
- Branch management.
- Customer management.
- Rental management.
- Maintenance management.
- Invoice management.
- Overdue rental detection.
- Fleet reporting.
- Database connectivity.
- Unit testing.
- Concurrent operations.

---

## 9. Development Approach

The project will follow four sprints.

| Sprint | Duration | Main Activities |
|---|---|---|
| Sprint 1 | Days 1–2 | Database design and sample data. |
| Sprint 2 | Days 3–5 | Entity classes and OOP implementation. |
| Sprint 3 | Days 6–8 | Services, exceptions, reports and concurrency. |
| Sprint 4 | Days 9–12 | ADO.NET, unit testing and integration. |

---
