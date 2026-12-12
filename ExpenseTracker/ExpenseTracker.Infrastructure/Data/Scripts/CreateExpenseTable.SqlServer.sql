IF OBJECT_ID(N'dbo.Expenses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Expenses
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Description NVARCHAR(MAX) NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        Category NVARCHAR(100) NOT NULL,
        Currency NVARCHAR(10) NOT NULL CONSTRAINT DF_Expenses_Currency DEFAULT 'INR',
        ExpenseDate DATETIME2 NOT NULL,
        CreatedAt DATETIME2 NOT NULL,
        UpdatedAt DATETIME2 NULL
    );
END;
