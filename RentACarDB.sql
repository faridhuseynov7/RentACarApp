IF DB_ID('RentACarDB') IS NULL
    CREATE DATABASE RentACarDB;
GO
USE RentACarDB;
GO

IF OBJECT_ID('Rentals', 'U') IS NOT NULL DROP TABLE Rentals;
IF OBJECT_ID('Cars', 'U') IS NOT NULL DROP TABLE Cars;
IF OBJECT_ID('Customers', 'U') IS NOT NULL DROP TABLE Customers;
IF OBJECT_ID('Categories', 'U') IS NOT NULL DROP TABLE Categories;
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;
GO

CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Role NVARCHAR(30) NOT NULL -- 'Admin' və ya 'Operator'
);

CREATE TABLE Categories (
    CategoryId INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL
);

CREATE TABLE Cars (
    CarId INT PRIMARY KEY IDENTITY(1,1),
    Brand NVARCHAR(80) NOT NULL,
    Model NVARCHAR(80) NOT NULL,
    PlateNumber NVARCHAR(20) UNIQUE NOT NULL,
    Year INT NOT NULL,
    DailyPrice DECIMAL(10, 2) NOT NULL,
    CategoryId INT NOT NULL FOREIGN KEY REFERENCES Categories(CategoryId),
    IsAvailable BIT NOT NULL DEFAULT 1
);

CREATE TABLE Customers (
    CustomerId INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(30) NOT NULL,
    DriverLicense NVARCHAR(50) UNIQUE NOT NULL
);

CREATE TABLE Rentals (
    RentalId INT PRIMARY KEY IDENTITY(1,1),
    CarId INT NOT NULL FOREIGN KEY REFERENCES Cars(CarId),
    CustomerId INT NOT NULL FOREIGN KEY REFERENCES Customers(CustomerId),
    RentDate DATETIME NOT NULL DEFAULT GETDATE(),
    Days INT NOT NULL,
    TotalPrice DECIMAL(10, 2) NOT NULL,
    ReturnDate DATETIME NULL
);
GO

-- İlkin istifadəçilər (Admin və Operator)
INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES
(N'admin', N'1234', N'Fərid Hüseynov (Admin)', N'Admin'),
(N'operator', N'1234', N'Ofelya Əliyeva (Menecer)', N'Operator');

-- Avtomobil kateqoriyaları
INSERT INTO Categories (CategoryName) VALUES
(N'Sedan'),
(N'SUV / Crossover'),
(N'Biznes / Premium'),
(N'Ekonom');

-- İlkin avtomobillər
INSERT INTO Cars (Brand, Model, PlateNumber, Year, DailyPrice, CategoryId, IsAvailable) VALUES
(N'BMW', N'530e G30 Hybrid', '90-AA-530', 2021, 140.00, 3, 1),
(N'Toyota', N'Camry', '99-BB-204', 2022, 95.00, 1, 1),
(N'Hyundai', N'Tucson', '77-CC-412', 2023, 85.00, 2, 1),
(N'Kia', N'Rio', '10-DD-808', 2021, 55.00, 4, 1),
(N'Mercedes-Benz', N'E300', '90-EE-300', 2022, 150.00, 3, 1);

-- İlkin müştərilər
INSERT INTO Customers (FullName, Phone, DriverLicense) VALUES
(N'Elvin Məmmədov', '+994 50 311 22 33', 'AZE-458921'),
(N'Aysel Kərimova', '+994 55 422 33 44', 'AZE-789123'),
(N'Rəşad Quliyev', '+994 70 533 44 55', 'AZE-654321');
GO
