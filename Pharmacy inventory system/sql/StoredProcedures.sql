USE PharmacyDB;
GO

IF OBJECT_ID('dbo.AddMedicine', 'P') IS NOT NULL DROP PROCEDURE dbo.AddMedicine;
GO
CREATE PROCEDURE dbo.AddMedicine
    @Name VARCHAR(200),
    @Category VARCHAR(100),
    @Price DECIMAL(18,2),
    @Quantity INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Medicines(Name, Category, Price, Quantity)
    VALUES(@Name, @Category, @Price, @Quantity);
END
GO

IF OBJECT_ID('dbo.SearchMedicine', 'P') IS NOT NULL DROP PROCEDURE dbo.SearchMedicine;
GO
CREATE PROCEDURE dbo.SearchMedicine
    @SearchTerm VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MedicineID, Name, Category, Price, Quantity
    FROM dbo.Medicines
    WHERE Name LIKE '%' + @SearchTerm + '%' OR Category LIKE '%' + @SearchTerm + '%'
    ORDER BY Name;
END
GO

IF OBJECT_ID('dbo.UpdateStock', 'P') IS NOT NULL DROP PROCEDURE dbo.UpdateStock;
GO
CREATE PROCEDURE dbo.UpdateStock
    @MedicineID INT,
    @Quantity INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Medicines
    SET Quantity = @Quantity
    WHERE MedicineID = @MedicineID;
END
GO

IF OBJECT_ID('dbo.RecordSale', 'P') IS NOT NULL DROP PROCEDURE dbo.RecordSale;
GO
CREATE PROCEDURE dbo.RecordSale
    @MedicineID INT,
    @QuantitySold INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentQty INT;
    SELECT @CurrentQty = Quantity FROM dbo.Medicines WHERE MedicineID = @MedicineID;

    IF @CurrentQty IS NULL
    BEGIN
        RAISERROR('Medicine not found.', 16, 1);
        RETURN;
    END

    IF @CurrentQty < @QuantitySold
    BEGIN
        RAISERROR('Insufficient stock.', 16, 1);
        RETURN;
    END

    INSERT INTO dbo.Sales(MedicineID, QuantitySold, SaleDate)
    VALUES(@MedicineID, @QuantitySold, GETDATE());

    UPDATE dbo.Medicines
    SET Quantity = Quantity - @QuantitySold
    WHERE MedicineID = @MedicineID;
END
GO

IF OBJECT_ID('dbo.GetAllMedicines', 'P') IS NOT NULL DROP PROCEDURE dbo.GetAllMedicines;
GO
CREATE PROCEDURE dbo.GetAllMedicines
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MedicineID, Name, Category, Price, Quantity
    FROM dbo.Medicines
    ORDER BY Name;
END
GO
