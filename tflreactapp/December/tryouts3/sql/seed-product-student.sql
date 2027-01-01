IF OBJECT_ID(N'dbo.Product', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Product (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0)
    );
END;

IF OBJECT_ID(N'dbo.Student', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Student (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Age TINYINT NOT NULL CHECK (Age BETWEEN 3 AND 100),
        Email NVARCHAR(254) NOT NULL UNIQUE
    );
END;

INSERT INTO dbo.Product (Name, Price)
SELECT sample.Name, sample.Price
FROM (VALUES
    (N'Notebook', CAST(79.00 AS DECIMAL(10,2))),
    (N'Pen', CAST(15.50 AS DECIMAL(10,2))),
    (N'Backpack', CAST(850.00 AS DECIMAL(10,2)))
) AS sample(Name, Price)
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Product AS existing
    WHERE existing.Name = sample.Name
);

INSERT INTO dbo.Student (Name, Age, Email)
SELECT sample.Name, sample.Age, sample.Email
FROM (VALUES
    (N'Aarav Patil', 19, N'aarav.patil@example.com'),
    (N'Siya Deshmukh', 20, N'siya.deshmukh@example.com'),
    (N'Rohan Joshi', 18, N'rohan.joshi@example.com')
) AS sample(Name, Age, Email)
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.Student AS existing
    WHERE existing.Email = sample.Email
);
