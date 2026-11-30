 /* =====================================================================
   Projector Reservation System - database setup (SQL Server / T-SQL)
   Run this whole script once in SSMS or the Visual Studio query window
   (SQL Server Object Explorer -> right-click server -> New Query).
   Safe to run again: it only creates what is missing.
   ===================================================================== */
   
IF DB_ID('ProjectorReservationDB') IS NULL
    CREATE DATABASE PrjectorReservationnDB;
GO

USE APPDEV;
GO

/* (optional) start from scratch: select and run these 4 lines first
DROP TABLE IF EXISTS dbo.tbl_repair_log;
DROP TABLE IF EXISTS dbo.tbl_reservation;
DROP TABLE IF EXISTS dbo.tbl_projector;
DROP TABLE IF EXISTS dbo.tbl_users;
*/

/* ---------------------------------------------------------------------
   tbl_users : registered users (plain-text password for this mini system)
   --------------------------------------------------------------------- */
IF OBJECT_ID('dbo.tbl_users', 'U') IS NULL
CREATE TABLE dbo.tbl_users (
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbl_users PRIMARY KEY,
    FullName  NVARCHAR(100) NOT NULL,
    Email     NVARCHAR(150) NOT NULL CONSTRAINT UQ_tbl_users_Email UNIQUE,
    Password  NVARCHAR(100) NOT NULL,
    Role      NVARCHAR(20)  NOT NULL CONSTRAINT DF_tbl_users_Role DEFAULT 'User',   -- 'Admin' or 'User'
    CreatedAt DATETIME      NOT NULL CONSTRAINT DF_tbl_users_CreatedAt DEFAULT GETDATE()
);
GO

/* ---------------------------------------------------------------------
   tbl_projector : equipment + stock
   TotalQty     = units owned
   AvailableQty = units that can still be reserved (goes down when reserved)
   --------------------------------------------------------------------- */
IF OBJECT_ID('dbo.tbl_projector', 'U') IS NULL
CREATE TABLE dbo.tbl_projector (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbl_projector PRIMARY KEY,
    Code         NVARCHAR(20)  NOT NULL CONSTRAINT UQ_tbl_projector_Code UNIQUE,
    Model        NVARCHAR(100) NOT NULL,
    Location     NVARCHAR(100) NOT NULL CONSTRAINT DF_tbl_projector_Location DEFAULT '',
    Condition    NVARCHAR(20)  NOT NULL CONSTRAINT DF_tbl_projector_Condition DEFAULT 'Available',  -- Available / Under Repair / Broken
    LastChecked  DATE          NOT NULL,
    TotalQty     INT           NOT NULL,
    AvailableQty INT           NOT NULL,
    CONSTRAINT CK_tbl_projector_Qty CHECK (TotalQty >= 0 AND AvailableQty >= 0 AND AvailableQty <= TotalQty)
);
GO

/* ---------------------------------------------------------------------
   tbl_reservation : who reserved which projector
   --------------------------------------------------------------------- */
IF OBJECT_ID('dbo.tbl_reservation', 'U') IS NULL
CREATE TABLE dbo.tbl_reservation (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbl_reservation PRIMARY KEY,
    UserId       INT          NOT NULL CONSTRAINT FK_tbl_reservation_user      FOREIGN KEY REFERENCES dbo.tbl_users(Id),
    ProjectorId  INT          NOT NULL CONSTRAINT FK_tbl_reservation_projector FOREIGN KEY REFERENCES dbo.tbl_projector(Id),
    ReservedDate DATE         NOT NULL,
    StartTime    NVARCHAR(10) NOT NULL,
    EndTime      NVARCHAR(10) NOT NULL,
    Status       NVARCHAR(20) NOT NULL CONSTRAINT DF_tbl_reservation_Status DEFAULT 'Pending',
    CreatedAt    DATETIME     NOT NULL CONSTRAINT DF_tbl_reservation_CreatedAt DEFAULT GETDATE(),
    UpdatedAt    DATETIME     NOT NULL CONSTRAINT DF_tbl_reservation_UpdatedAt DEFAULT GETDATE(),
    UserSeen     INT          NOT NULL CONSTRAINT DF_tbl_reservation_UserSeen DEFAULT 1,   -- 0 = unread notification
    CONSTRAINT CK_tbl_reservation_Status CHECK (Status IN ('Pending', 'Approved', 'Rejected', 'In Use', 'Returned'))
);
GO

/* ---------------------------------------------------------------------
   tbl_repair_log : repair history
   --------------------------------------------------------------------- */
IF OBJECT_ID('dbo.tbl_repair_log', 'U') IS NULL
CREATE TABLE dbo.tbl_repair_log (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tbl_repair_log PRIMARY KEY,
    ProjectorId INT           NOT NULL CONSTRAINT FK_tbl_repair_log_projector FOREIGN KEY REFERENCES dbo.tbl_projector(Id) ON DELETE CASCADE,
    LoggedDate  DATE          NOT NULL,
    Issue       NVARCHAR(200) NOT NULL,
    Technician  NVARCHAR(100) NOT NULL,
    Status      NVARCHAR(20)  NOT NULL      -- Under Repair / Completed
);
GO

/* =====================================================================
   Starting data
   ===================================================================== */

-- Admin account (login: admin / admin123)
IF NOT EXISTS (SELECT 1 FROM dbo.tbl_users WHERE Email = 'admin')
    INSERT INTO dbo.tbl_users (FullName, Email, Password, Role)
    VALUES ('Administrator', 'admin', 'admin123', 'Faculty');
GO

-- Projectors: Code, Model, Location, Condition, LastChecked, TotalQty, AvailableQty
IF NOT EXISTS (SELECT 1 FROM dbo.tbl_projector)
    INSERT INTO dbo.tbl_projector (Code, Model, Location, Condition, LastChecked, TotalQty, AvailableQty)
    VALUES
        ('PJ-01', 'Mini M1', 'AV Room',     'Available',    DATEADD(DAY,  -5, CAST(GETDATE() AS DATE)), 3, 3),
        ('PJ-02', 'Mini M1', 'AV Room',     'Available',    DATEADD(DAY,  -3, CAST(GETDATE() AS DATE)), 2, 2),
        ('PJ-03', 'Mini M2', 'AV Room',     'Available',    DATEADD(DAY,  -6, CAST(GETDATE() AS DATE)), 2, 2),
        ('PJ-04', 'Mini M2', 'AV Room',     'Available',    DATEADD(DAY,  -9, CAST(GETDATE() AS DATE)), 1, 1),
        ('PJ-05', 'Mini M2', 'AV Room',     'Available',    DATEADD(DAY,  -7, CAST(GETDATE() AS DATE)), 2, 2),
        ('PJ-06', 'Mini M2', 'Repair desk', 'Under Repair', DATEADD(DAY,  -3, CAST(GETDATE() AS DATE)), 1, 1),
        ('PJ-07', 'Mini M1', 'Repair desk', 'Broken',       DATEADD(DAY, -10, CAST(GETDATE() AS DATE)), 1, 1);
GO

-- Repair logs
IF NOT EXISTS (SELECT 1 FROM dbo.tbl_repair_log)
    INSERT INTO dbo.tbl_repair_log (ProjectorId, LoggedDate, Issue, Technician, Status)
    SELECT p.Id, v.LoggedDate, v.Issue, v.Technician, v.Status
    FROM (VALUES
        ('PJ-06', DATEADD(DAY,  -3, CAST(GETDATE() AS DATE)), 'Lamp not turning on', 'Ramon D.', 'Under Repair'),
        ('PJ-02', DATEADD(DAY, -20, CAST(GETDATE() AS DATE)), 'Cracked lens cover',  'Ramon D.', 'Completed'),
        ('PJ-04', DATEADD(DAY, -40, CAST(GETDATE() AS DATE)), 'Loose HDMI port',     'Ramon D.', 'Completed')
    ) AS v (Code, LoggedDate, Issue, Technician, Status)
    JOIN dbo.tbl_projector p ON p.Code = v.Code;
GO



-- Quick check
SELECT Code, Model, Condition, AvailableQty, TotalQty FROM dbo.tbl_projector;
GO

