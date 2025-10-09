-- =============================================
-- Notes Application - Database Setup Script
-- =============================================

-- Check if database exists, create if not
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'NotesAppDb')
BEGIN
    CREATE DATABASE NotesAppDb;
    PRINT 'Database NotesAppDb created successfully.';
END
ELSE
BEGIN
    PRINT 'Database NotesAppDb already exists.';
END
GO

-- Switch to the database
USE NotesAppDb;
GO

-- Create Users table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        Id INT IDENTITY(1, 1) PRIMARY KEY,
        Username NVARCHAR(100) UNIQUE NOT NULL,
        PasswordHash NVARCHAR(255) NOT NULL
    );
    PRINT 'Table Users created successfully.';
END
ELSE
BEGIN
    PRINT 'Table Users already exists.';
END
GO

-- Create Notes table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Notes')
BEGIN
    CREATE TABLE Notes (
        Id INT IDENTITY(1, 1) PRIMARY KEY,
        User_Id INT NOT NULL,
        Title NVARCHAR(255) NOT NULL,
        Contents NVARCHAR(MAX) NULL,
        Created_At DATETIME2 NULL DEFAULT CURRENT_TIMESTAMP,
        Updated_At DATETIME2 NULL,
        CONSTRAINT FK_Notes_Users FOREIGN KEY (User_Id) REFERENCES Users(Id)
    );
    PRINT 'Table Notes created successfully.';
END
ELSE
BEGIN
    PRINT 'Table Notes already exists.';
END
GO

-- Verify tables were created
PRINT '';
PRINT 'Database setup complete. Tables:';
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO
