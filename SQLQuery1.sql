--Create the database FleetFlowDB
CREATE DATABASE FleetFlowDB

--Use the database
USE FleetFlowDB;

--Create the Branch table
CREATE TABLE Branch (BranchID INT IDENTITY(1,1) PRIMARY KEY,
BranchName NVARCHAR(100), 
City NVARCHAR(50));

--Create the Vehicle table
CREATE TABLE Vehicle (VehicleID INT IDENTITY(1,1) PRIMARY KEY, 
PlateNumber NVARCHAR(20) NOT NULL UNIQUE, 
Category NVARCHAR(30), 
Make NVARCHAR(50), 
Model NVARCHAR(50), 
Mileage INT DEFAULT 0, 
BranchID INT FOREIGN KEY REFERENCES Branch(BranchID), 
Status NVARCHAR(20) DEFAULT 'Available');

--Create the Customer table
CREATE TABLE Customer (CustomerID INT IDENTITY(1,1) PRIMARY KEY, 
FirstName NVARCHAR(50),
LastName NVARCHAR(50), 
LicenseNumber NVARCHAR(30) UNIQUE, 
Phone NVARCHAR(20));

--Create the Rental table
CREATE TABLE Rental (RentalID INT IDENTITY(1,1) PRIMARY KEY,
VehicleID INT FOREIGN KEY REFERENCES Vehicle(VehicleID), 
CustomerID INT FOREIGN KEY REFERENCES Customer(CustomerID), 
StartDate DATE NOT NULL,
ExpectedReturnDate DATE NOT NULL, 
ActualReturnDate DATE, 
DailyRate DECIMAL(10,2) CHECK(DailyRate>=0));

--Create the MaintenanceLog table
CREATE TABLE MaintenanceLog (LogID INT IDENTITY(1,1) PRIMARY KEY, 
VehicleID INT FOREIGN KEY REFERENCES Vehicle(VehicleID), 
ServiceDate DATE, 
Description NVARCHAR(200), 
Cost DECIMAL(10,2));

--Create the Invoice table
CREATE TABLE Invoice (InvoiceID INT IDENTITY(1,1) PRIMARY KEY, 
RentalID INT FOREIGN KEY REFERENCES Rental(RentalID), 
TotalAmount DECIMAL(10,2), 
LateFee DECIMAL(10,2) DEFAULT 0, 
IssuedDate DATE);

--Insert Branch Records
INSERT INTO Branch (BranchName,City) VALUES 
('Chennai Central','Chennai'),
('Coimbatore Main','Coimbatore'),
('Bangalore North','Bangalore'),
('Hyderabad Central','Hyderabad'),
('Kochi Branch','Kochi'),
('Madurai Branch','Madurai'),
('Salem Branch','Salem'),
('Trichy Branch','Trichy'),
('Mysore Branch','Mysore'),
('Pune Branch','Pune');

--Insert Vehicle records
INSERT INTO Vehicle
(PlateNumber, Category, Make, Model, Mileage, BranchID, Status)
VALUES
('TN01AB1001', 'Car', 'Toyota', 'Innova', 15000, 1, 'Available'),
('TN02AB1002', 'Car', 'Hyundai', 'Creta', 12000, 2, 'Available'),
('KA03AB1003', 'Van', 'Maruti', 'Ertiga', 18000, 3, 'Available'),
('TS04AB1004', 'Light Truck', 'Tata', 'Ace', 22000, 4, 'Available'),
('KL05AB1005', 'Van', 'Force', 'Traveller', 25000, 5, 'Available'),
('TN06AB1006', 'Car', 'Honda', 'City', 14000, 6, 'Available'),
('TN07AB1007', 'Car', 'Kia', 'Seltos', 16000, 7, 'Available'),
('TN08AB1008', 'Light Truck', 'Mahindra', 'Bolero', 30000, 8, 'Available'),
('KA09AB1009', 'Car', 'Maruti', 'Swift', 11000, 9, 'Available'),
('MH10AB1010', 'Van', 'Renault', 'Triber', 19000, 10, 'Available');

--Insert customer records
INSERT INTO Customer
(FirstName, LastName, LicenseNumber, Phone)
VALUES
('Aarav', 'Kumar', 'DL10001', '9876543210'),
('Diya', 'Sharma', 'DL10002', '9876543211'),
('Arjun', 'Rajan', 'DL10003', '9876543212'),
('Ananya', 'Iyer', 'DL10004', '9876543213'),
('Vijay', 'Reddy', 'DL10005', '9876543214'),
('Meera', 'Nair', 'DL10006', '9876543215'),
('Kavin', 'Raj', 'DL10007', '9876543216'),
('Priya', 'Patel', 'DL10008', '9876543217'),
('Rahul', 'Joseph', 'DL10009', '9876543218'),
('Kavya', 'Menon', 'DL10010', '9876543219');

--Insert Rental records
INSERT INTO Rental
(VehicleID,CustomerID,StartDate,ExpectedReturnDate,ActualReturnDate,DailyRate)
SELECT VehicleID,CustomerID,StartDate,ExpectedReturnDate,ActualReturnDate,DailyRate
FROM Rental_Import;

--Insert MaintenanceLog records
INSERT INTO MaintenanceLog
(VehicleID, ServiceDate, Description, Cost)
VALUES
(1, '2025-02-10', 'Oil and filter change', 2500.00),
(2, '2025-02-15', 'Brake inspection and service', 4200.00),
(3, '2025-02-20', 'Tyre replacement', 6800.00),
(4, '2025-02-25', 'Engine diagnostics', 3500.00),
(5, '2025-03-01', 'General preventive maintenance', 5100.00),
(6, '2025-03-05', 'Battery replacement', 4500.00),
(7, '2025-03-10', 'Wheel alignment', 1800.00),
(8, '2025-03-15', 'Clutch repair', 7200.00),
(9, '2025-03-20', 'Air conditioning service', 3000.00),
(10, '2025-03-25', 'Suspension inspection', 5600.00),
(1, '2025-04-02', 'Engine oil replacement', 2800.00),
(2, '2025-04-07', 'Front brake pad replacement', 3900.00),
(3, '2025-04-12', 'Rear tyre replacement', 5200.00),
(4, '2025-04-17', 'Battery inspection', 1200.00),
(5, '2025-04-22', 'Transmission service', 6500.00),
(6, '2025-04-27', 'Air filter replacement', 1500.00),
(7, '2025-05-02', 'Coolant replacement', 1800.00),
(8, '2025-05-07', 'Clutch plate replacement', 8500.00),
(9, '2025-05-12', 'AC gas refill', 2200.00),
(10, '2025-05-17', 'Suspension repair', 7500.00);

--Insert invoice records
INSERT INTO Invoice(RentalID, TotalAmount, LateFee, IssuedDate)
SELECT RentalID,(DATEDIFF(DAY, StartDate, ExpectedReturnDate) * DailyRate)+
(CASE 
WHEN ActualReturnDate > ExpectedReturnDate
THEN DATEDIFF(DAY, ExpectedReturnDate, ActualReturnDate) * 500
ELSE 0
END),
CASE
WHEN ActualReturnDate > ExpectedReturnDate
THEN DATEDIFF(DAY, ExpectedReturnDate, ActualReturnDate) * 500
ELSE 0
END,
COALESCE(ActualReturnDate, ExpectedReturnDate)
FROM Rental;

SELECT * FROM Branch
SELECT * FROM Vehicle
SELECT * FROM Customer
SELECT * FROM Rental
SELECT * FROM MaintenanceLog
SELECT * FROM Invoice