IF DB_ID(N'SmartCampusDB') IS NULL
BEGIN
    CREATE DATABASE SmartCampusDB;
END
GO

USE SmartCampusDB;
GO

IF OBJECT_ID(N'dbo.ServiceRequests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ServiceRequests
    (
        RequestId INT IDENTITY(1,1) PRIMARY KEY,
        StudentName NVARCHAR(100) NOT NULL,
        Department NVARCHAR(100) NOT NULL,
        ServiceType NVARCHAR(50) NOT NULL,
        Description NVARCHAR(500) NOT NULL,
        Priority NVARCHAR(20) NOT NULL CONSTRAINT DF_ServiceRequests_Priority DEFAULT 'Medium',
        Status NVARCHAR(20) NOT NULL CONSTRAINT DF_ServiceRequests_Status DEFAULT 'Pending',
        RequestDate DATETIME2 NOT NULL CONSTRAINT DF_ServiceRequests_RequestDate DEFAULT SYSDATETIME()
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.ServiceRequests)
BEGIN
    INSERT INTO dbo.ServiceRequests
        (StudentName, Department, ServiceType, Description, Priority, Status)
    VALUES
        (N'Muni Somesh', N'CSE', N'IT Support', N'Wi-Fi connectivity issue in the computer lab.', N'High', N'Pending'),
        (N'Abhay Sai', N'CSE', N'Maintenance', N'Projector is not working in classroom.', N'Medium', N'In Progress'),
        (N'Yeruva S', N'CSE', N'Library', N'Request for access to reference books.', N'Low', N'Completed');
END
GO

SELECT * FROM dbo.ServiceRequests ORDER BY RequestId;
GO
