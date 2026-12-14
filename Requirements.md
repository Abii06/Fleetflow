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

## 8. Data Structure Selection

Appropriate data structures will be selected based on the operations performed by FleetFlow.

| Data Structure | Application | Reason |
|---|---|---|
| Array | Fixed-size sample data | Stores a collection of elements. |
| List | Vehicle and rental collections | Supports dynamic collections. |
| Dictionary | Vehicle lookup by ID | Provides fast average key-based lookup. |
| HashSet | Duplicate plate number detection | Prevents duplicate elements. |
| Stack | Recent rental history exercise | Demonstrates LIFO operations. |
| Queue | Rental request processing exercise | Demonstrates FIFO operations. |
| Binary Search Tree | Vehicle category search exercise | Demonstrates hierarchical searching. |
| Graph | Branch relationship exercise | Represents connected locations or resources. |

Note: Some structures are included for training and algorithm practice. The SQL Server database remains the primary persistent storage mechanism.

---

## 9. Algorithm Selection

Algorithms will be selected according to the requirements of the application.

| Algorithm / Technique | Application |
|---|---|
| Linear Search | Search vehicles in an unsorted collection. |
| Binary Search | Search vehicles in a sorted collection. |
| Bubble Sort | Understand basic sorting operations. |
| Insertion Sort | Sort small collections. |
| Selection Sort | Practise sorting and selection. |
| Merge Sort | Practise divide-and-conquer sorting. |
| Quick Sort | Practise efficient sorting. |
| Hashing | Detect duplicate registration numbers. |
| Greedy Algorithm | Explore vehicle allocation strategies. |
| BFS | Traverse a branch relationship graph. |
| DFS | Explore connected branches or resources. |
| Two Pointer | Practise processing sorted collections. |
| Sliding Window | Analyse consecutive rental periods. |
| Dynamic Programming | Practise optimisation problems using suitable examples. |

### Complexity Analysis

We will analyse the time and space complexity of important operations.

| Operation | Approach | Time Complexity |
|---|---|---|
| Vehicle Search | Linear Search | O(n) |
| Vehicle Search | Binary Search | O(log n) |
| Vehicle Lookup | Dictionary | O(1) average |
| Duplicate Detection | HashSet | O(1) average per lookup |
| Sorting | Merge Sort | O(n log n) |
| Sorting | Bubble Sort | O(n²) |

Complexity values represent typical algorithmic performance, not guaranteed execution times.

---

## 10. Project Scope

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

### Excluded from the Project

- Web application.
- REST API.
- Graphical user interface.
- Online payment gateway.

The application will operate through a menu-driven console interface.

---

## 11. Development Approach

The project will follow four sprints.

| Sprint | Duration | Main Activities |
|---|---|---|
| Sprint 1 | Days 1–2 | Database design and sample data. |
| Sprint 2 | Days 3–5 | Entity classes and OOP implementation. |
| Sprint 3 | Days 6–8 | Services, exceptions, reports and concurrency. |
| Sprint 4 | Days 9–12 | ADO.NET, unit testing and integration. |

---

## 12. Step 1 Completion Checklist

- [ ] Understand the FleetFlow business problem.
- [ ] Identify all six database entities.
- [ ] Understand the entity relationships.
- [ ] Identify functional requirements.
- [ ] Identify business rules.
- [ ] Understand suitable data structures.
- [ ] Understand basic algorithm choices and Big-O.
- [ ] Document the problem statement.

---

## 13. Next Step

**Step 2 – Project Setup and Agile Planning**

The next phase will cover:

- Git and GitLab repository setup.
- Project folder structure.
- Agile and Scrum concepts.
- Product backlog.
- Epics and user stories.
- INVEST criteria.
- Given/When/Then acceptance criteria.
- Definition of Ready and Definition of Done.
- Story points and sprint planning.

After completing project setup and Agile planning, we will proceed to SQL Server database design.

---

**Project:** FleetFlow – Vehicle Rental and Logistics Management System  
**Phase:** Step 1 – Problem Framing  
**Status:** Problem analysis and initial design documented.