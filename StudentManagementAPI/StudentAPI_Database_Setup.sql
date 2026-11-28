-- ========================================================
-- Lab 10: Student Management REST API using ASP.NET Core
-- Database and Table Creation Script
-- Target: (localdb)\MSSQLLocalDB
-- ========================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'StudentAPI')
BEGIN
    CREATE DATABASE StudentAPI;
END
GO

USE StudentAPI;
GO

IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Students' AND xtype='U')
BEGIN
    CREATE TABLE Students (
        Id     INT IDENTITY(1,1) PRIMARY KEY,
        Name   NVARCHAR(100) NOT NULL,
        Email  NVARCHAR(100) NOT NULL,
        Course NVARCHAR(50)  NOT NULL
    );

    -- Initial sample seed record
    INSERT INTO Students (Name, Email, Course)
    VALUES ('Aarav Shah', 'aarav@example.com', 'B.Tech CE');
END
GO

-- Verify table data
SELECT * FROM Students;
GO
