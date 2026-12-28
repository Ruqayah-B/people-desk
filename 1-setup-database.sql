/* People Desk: a small sample HR database. Open in SSMS and press F5.
   Safe to run again: it only rebuilds its own database, PeopleDeskDemo.
   All names are fictional. */
IF DB_ID(N'PeopleDeskDemo') IS NULL
    CREATE DATABASE PeopleDeskDemo;
GO
USE PeopleDeskDemo;
GO
DROP PROCEDURE IF EXISTS dbo.usp_Leave_Approve;
DROP PROCEDURE IF EXISTS dbo.usp_Leave_Submit;
DROP PROCEDURE IF EXISTS dbo.usp_Leave_CheckBalance;
DROP PROCEDURE IF EXISTS dbo.usp_Leave_List;
DROP PROCEDURE IF EXISTS dbo.usp_Employee_GetCarriedDays;
DROP PROCEDURE IF EXISTS dbo.usp_Employee_List;
DROP TABLE IF EXISTS dbo.LeaveRequests;
DROP TABLE IF EXISTS dbo.CarriedDays;
DROP TABLE IF EXISTS dbo.Employees;
GO
CREATE TABLE dbo.Employees (
    EmployeeId   INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(80) NOT NULL,
    Department   NVARCHAR(60) NOT NULL,
    EntitledDays DECIMAL(5,1) NOT NULL
);
CREATE TABLE dbo.CarriedDays (
    EmployeeId INT PRIMARY KEY REFERENCES dbo.Employees (EmployeeId),
    Days       DECIMAL(5,1) NOT NULL,
    ValidTo    DATE NOT NULL
);
CREATE TABLE dbo.LeaveRequests (
    RequestId  INT IDENTITY(5001,1) PRIMARY KEY,
    EmployeeId INT NOT NULL REFERENCES dbo.Employees (EmployeeId),
    LeaveType  NVARCHAR(20) NOT NULL,
    StartDate  DATE NOT NULL,
    Days       DECIMAL(5,1) NOT NULL,
    Status     NVARCHAR(20) NOT NULL DEFAULT N'Pending'
);
GO
DECLARE @Today DATE = CAST(GETDATE() AS DATE);

INSERT INTO dbo.Employees (FullName, Department, EntitledDays)
VALUES (N'Sara Alharbi', N'Information Technology', 22),
       (N'Omar Alghamdi', N'Finance', 22),
       (N'Noura Alshehri', N'Human Resources', 30),
       (N'Khalid Alzahrani', N'Operations', 22);

INSERT INTO dbo.CarriedDays (EmployeeId, Days, ValidTo)
VALUES (1, 4, DATEADD(DAY, 90, @Today)),
       (2, 3, DATEADD(DAY, -1, @Today)),
       (3, 5, DATEADD(DAY, 90, @Today));

INSERT INTO dbo.LeaveRequests (EmployeeId, LeaveType, StartDate, Days, Status)
VALUES (2, N'Annual',    DATEADD(DAY, -20, @Today), 2, N'Approved'),
       (1, N'Emergency', DATEADD(DAY, -8, @Today),  1, N'Approved'),
       (3, N'Annual',    DATEADD(DAY, 12, @Today),  5, N'Pending'),
       (1, N'Annual',    DATEADD(DAY, 20, @Today),  3, N'Pending');
GO
CREATE PROCEDURE dbo.usp_Employee_List
AS
BEGIN
    SET NOCOUNT ON;
    SELECT EmployeeId, FullName FROM dbo.Employees ORDER BY EmployeeId;
END
GO
CREATE PROCEDURE dbo.usp_Employee_GetCarriedDays
    @EmployeeId INT,
    @Days       DECIMAL(5,1) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT @Days = Days
    FROM   dbo.CarriedDays
    WHERE  EmployeeId = @EmployeeId
      AND  ValidTo >= CAST(GETDATE() AS DATE);
END
GO
CREATE PROCEDURE dbo.usp_Leave_CheckBalance
    @EmployeeId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Entitled DECIMAL(5,1),
            @Carried  DECIMAL(5,1),
            @Used     DECIMAL(5,1);

    SELECT @Entitled = EntitledDays
    FROM   dbo.Employees
    WHERE  EmployeeId = @EmployeeId;

    SELECT @Used = ISNULL(SUM(Days), 0)
    FROM   dbo.LeaveRequests
    WHERE  EmployeeId = @EmployeeId;

    EXEC dbo.usp_Employee_GetCarriedDays
         @EmployeeId = @EmployeeId,
         @Days       = @Carried OUTPUT;

    SELECT @Entitled + @Carried - @Used AS RemainingDays;
END
GO
CREATE PROCEDURE dbo.usp_Leave_Submit
    @EmployeeId INT,
    @LeaveType  NVARCHAR(20),
    @StartDate  DATE,
    @Days       DECIMAL(5,1)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.LeaveRequests (EmployeeId, LeaveType, StartDate, Days)
    VALUES (@EmployeeId, @LeaveType, @StartDate, @Days);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS RequestId;
END
GO
CREATE PROCEDURE dbo.usp_Leave_Approve
    @RequestId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.LeaveRequests
    SET    Status = N'Approved'
    WHERE  RequestId = @RequestId
      AND  Status = N'Pending';

    IF @@ROWCOUNT = 0
        THROW 50001, N'No pending request with this number.', 1;
END
GO
CREATE PROCEDURE dbo.usp_Leave_List
AS
BEGIN
    SET NOCOUNT ON;
    SELECT  r.RequestId, e.FullName AS Employee, e.Department, r.LeaveType, r.StartDate, r.Days, r.Status
    FROM    dbo.LeaveRequests r
    JOIN    dbo.Employees e ON e.EmployeeId = r.EmployeeId
    ORDER BY r.RequestId DESC;
END
GO
PRINT 'PeopleDeskDemo is ready.';
GO
