---- Create IT410Week2Demo database if it doesn't exist
--IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'IT410Week2Demo')
--BEGIN
--    CREATE DATABASE IT410Week2Demo;
--    PRINT 'Database IT410Week2Demo created.';
--END
--GO

--USE IT410Week2Demo;
--GO

---- Create Customers table if it doesn't exist
--IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Customers' AND xtype='U')
--BEGIN
--    CREATE TABLE Customers (
--        CustomerID INT IDENTITY(1,1) PRIMARY KEY,
--        FirstName NVARCHAR(50) NOT NULL,
--        LastName NVARCHAR(50) NOT NULL,
--        Email NVARCHAR(100) UNIQUE,
--        Phone NVARCHAR(20),
--        Address NVARCHAR(100),
--        City NVARCHAR(50),
--        State NVARCHAR(2),
--        ZipCode NVARCHAR(10),
--        DateCreated DATETIME DEFAULT GETDATE()
--    );
    
--    -- Insert sample data for testing
--    INSERT INTO Customers (FirstName, LastName, Email, Phone, Address, City, State, ZipCode)
--    VALUES
--    ('John', 'Doe', 'john.doe@email.com', '555-0101', '123 Main St', 'Anytown', 'CA', '90210'),
--    ('Jane', 'Smith', 'jane.smith@email.com', '555-0102', '456 Oak Ave', 'Somecity', 'NY', '10001'),
--    ('Robert', 'Johnson', 'bob.johnson@email.com', '555-0103', '789 Pine Rd', 'Otherville', 'TX', '73301'),
--    ('Alice', 'Williams', 'alice.williams@email.com', '555-0104', '321 Elm St', 'Anytown', 'CA', '90210'),
--    ('Michael', 'Brown', 'michael.brown@email.com', '555-0105', '654 Maple Dr', 'Smalltown', 'FL', '33101'),
--    ('Sarah', 'Davis', 'sarah.davis@email.com', '555-0106', '987 Birch Ln', 'Bigcity', 'IL', '60601'),
--    ('David', 'Miller', 'david.miller@email.com', '555-0107', '147 Cedar Rd', 'Mountainview', 'CO', '80201');
    
--    PRINT 'Customers table created and populated with 7 sample records.';
--END
--ELSE
--BEGIN
--    -- Clear and repopulate if table exists (for clean testing)
--    DELETE FROM Customers;
    
--    INSERT INTO Customers (FirstName, LastName, Email, Phone, Address, City, State, ZipCode)
--    VALUES
--    ('John', 'Doe', 'john.doe@email.com', '555-0101', '123 Main St', 'Anytown', 'CA', '90210'),
--    ('Jane', 'Smith', 'jane.smith@email.com', '555-0102', '456 Oak Ave', 'Somecity', 'NY', '10001'),
--    ('Robert', 'Johnson', 'bob.johnson@email.com', '555-0103', '789 Pine Rd', 'Otherville', 'TX', '73301'),
--    ('Alice', 'Williams', 'alice.williams@email.com', '555-0104', '321 Elm St', 'Anytown', 'CA', '90210');
    
--    PRINT 'Customers table already exists. Cleared and populated with 4 sample records.';
--END
--GO

---- Verify the data
--SELECT 'Customer Count: ' + CAST(COUNT(*) AS VARCHAR(10)) AS Result FROM Customers;
--SELECT * FROM Customers ORDER BY CustomerID;
--GO


/*
SQL Script for IT410 Week 2 Lab
Run this in SQL Server Management Studio (SSMS)
Connect to: DESKTOP-4CA94NS\JCW2025HOMEPCSQL
*/

PRINT '=== Creating Database and Table for ADO.NET Lab ===';
PRINT 'Target Server: ' + @@SERVERNAME;
PRINT '';

-- 1. Create database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'IT410Week2Demo')
BEGIN
    CREATE DATABASE IT410Week2Demo;
    PRINT '✅ Database "IT410Week2Demo" created successfully.';
END
ELSE
BEGIN
    PRINT '⚠️  Database "IT410Week2Demo" already exists.';
END
GO

-- 2. Use the database
USE IT410Week2Demo;
GO

PRINT '';
PRINT 'Now working in IT410Week2Demo database...';
PRINT '';

-- 3. Create Customers table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = 'Customers' AND xtype = 'U')
BEGIN
    CREATE TABLE Customers (
        CustomerID INT IDENTITY(1,1) PRIMARY KEY,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        Email NVARCHAR(100) UNIQUE,
        Phone NVARCHAR(20),
        Address NVARCHAR(100),
        City NVARCHAR(50),
        State NVARCHAR(2),
        ZipCode NVARCHAR(10),
        DateCreated DATETIME DEFAULT GETDATE()
    );
    
    PRINT '✅ Customers table created successfully.';
    
    -- 4. Insert sample data
    INSERT INTO Customers (FirstName, LastName, Email, Phone, Address, City, State, ZipCode)
    VALUES
    ('John', 'Doe', 'john.doe@email.com', '555-0101', '123 Main St', 'Anytown', 'CA', '90210'),
    ('Jane', 'Smith', 'jane.smith@email.com', '555-0102', '456 Oak Ave', 'Somecity', 'NY', '10001'),
    ('Robert', 'Johnson', 'bob.johnson@email.com', '555-0103', '789 Pine Rd', 'Otherville', 'TX', '73301'),
    ('Alice', 'Williams', 'alice.williams@email.com', '555-0104', '321 Elm St', 'Anytown', 'CA', '90210');
    
    PRINT '✅ Sample data inserted (4 customers).';
END
ELSE
BEGIN
    PRINT '⚠️  Customers table already exists.';
    
    -- Check if table has data
    DECLARE @RowCount INT;
    SELECT @RowCount = COUNT(*) FROM Customers;
    
    IF @RowCount = 0
    BEGIN
        PRINT '⚠️  Table exists but is empty. Inserting sample data...';
        
        INSERT INTO Customers (FirstName, LastName, Email, Phone, Address, City, State, ZipCode)
        VALUES
        ('John', 'Doe', 'john.doe@email.com', '555-0101', '123 Main St', 'Anytown', 'CA', '90210'),
        ('Jane', 'Smith', 'jane.smith@email.com', '555-0102', '456 Oak Ave', 'Somecity', 'NY', '10001');
        
        PRINT '✅ Added 2 sample customers.';
    END
    ELSE
    BEGIN
        PRINT '✅ Table already has ' + CAST(@RowCount AS VARCHAR(10)) + ' row(s).';
    END
END
GO

PRINT '';
PRINT '=== Verification ===';
PRINT '';

-- 5. Verify everything worked
DECLARE @CustomerCount INT;
SELECT @CustomerCount = COUNT(*) FROM Customers;
PRINT 'Total customers in database: ' + CAST(@CustomerCount AS VARCHAR(10));

PRINT '';
PRINT 'Sample data:';
SELECT TOP 3 CustomerID, FirstName, LastName, City, State 
FROM Customers 
ORDER BY CustomerID;

PRINT '';
PRINT '=== Script completed successfully ===';
PRINT 'You can now run the C# application.';
GO