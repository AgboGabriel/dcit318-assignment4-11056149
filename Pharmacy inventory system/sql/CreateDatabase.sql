-- Create database and schema for PharmacyDB
IF DB_ID('PharmacyDB') IS NULL
BEGIN
    CREATE DATABASE PharmacyDB;
END;
GO

USE PharmacyDB;
GO

-- Medicines table
IF OBJECT_ID('dbo.Medicines','U') IS NOT NULL DROP TABLE dbo.Medicines;
CREATE TABLE dbo.Medicines(
    MedicineID INT IDENTITY(1,1) PRIMARY KEY,
    Name       VARCHAR(200) NOT NULL,
    Category   VARCHAR(100) NOT NULL,
    Price      DECIMAL(18,2) NOT NULL CHECK(Price >= 0),
    Quantity   INT NOT NULL CHECK(Quantity >= 0)
);

-- Sales table
IF OBJECT_ID('dbo.Sales','U') IS NOT NULL DROP TABLE dbo.Sales;
CREATE TABLE dbo.Sales(
    SaleID       INT IDENTITY(1,1) PRIMARY KEY,
    MedicineID   INT NOT NULL,
    QuantitySold INT NOT NULL CHECK(QuantitySold > 0),
    SaleDate     DATETIME NOT NULL DEFAULT(GETDATE()),
    CONSTRAINT FK_Sales_Medicines FOREIGN KEY (MedicineID) REFERENCES dbo.Medicines(MedicineID)
);
GO
