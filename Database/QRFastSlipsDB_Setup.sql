/*
    QRFastSlips - Database setup script
    Creates QRFastSlipsDB schema and a default admin user.

    Default admin:  admin / Admin123!
    !!! Change the admin password right after first login !!!
*/

IF DB_ID(N'QRFastSlipsDB') IS NULL
    CREATE DATABASE QRFastSlipsDB;
GO

USE QRFastSlipsDB;
GO

/* ---------- Users ---------- */
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        Id                  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Username            NVARCHAR(100)  NOT NULL,
        PasswordHash        NVARCHAR(500)  NOT NULL,
        FullName            NVARCHAR(200)  NULL,
        IsActive            BIT            NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
        CreatedAtUtc        DATETIME2(7)   NOT NULL CONSTRAINT DF_Users_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
        LastLoginAtUtc      DATETIME2(7)   NULL,
        Role                NVARCHAR(50)   NOT NULL CONSTRAINT DF_Users_Role DEFAULT ('User'),
        FailedLoginAttempts INT            NOT NULL CONSTRAINT DF_Users_FailedLoginAttempts DEFAULT (0),
        LockoutEndUtc       DATETIME2(7)   NULL,
        CONSTRAINT UQ_Users_Username UNIQUE (Username),
        CONSTRAINT CK_Users_Role CHECK (Role IN ('User', 'Admin'))
    );
END
GO

/* ---------- BulutErpSettings (single row, Id = 1) ---------- */
IF OBJECT_ID(N'dbo.BulutErpSettings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BulutErpSettings
    (
        Id                 INT            NOT NULL CONSTRAINT PK_BulutErpSettings PRIMARY KEY,
        ClientIdEnc        NVARCHAR(MAX)  NOT NULL,
        ClientSecretEnc    NVARCHAR(MAX)  NOT NULL,
        UsernameEnc        NVARCHAR(MAX)  NOT NULL,
        PasswordEnc        NVARCHAR(MAX)  NOT NULL,
        FirmNrEnc          NVARCHAR(MAX)  NOT NULL,
        AccessTokenEnc     NVARCHAR(MAX)  NULL,
        TokenObtainedAtUtc DATETIME2(7)   NULL,
        TokenExpiresAtUtc  DATETIME2(7)   NULL,
        LastTestResult     BIT            NULL,
        LastTestedAtUtc    DATETIME2(7)   NULL,
        LastErrorMessage   NVARCHAR(1000) NULL,
        CreatedAtUtc       DATETIME2(7)   NOT NULL CONSTRAINT DF_BulutErpSettings_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
        UpdatedAtUtc       DATETIME2(7)   NOT NULL CONSTRAINT DF_BulutErpSettings_UpdatedAtUtc DEFAULT (SYSUTCDATETIME()),
        BaseUrlEnc         NVARCHAR(MAX)  NOT NULL,
        ServerCodeEnc      NVARCHAR(MAX)  NOT NULL,
        CONSTRAINT CK_BulutErpSettings_SingleRow CHECK (Id = 1)
    );
END
GO

/* ---------- DataProtectionKeys ---------- */
IF OBJECT_ID(N'dbo.DataProtectionKeys', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DataProtectionKeys
    (
        Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DataProtectionKeys PRIMARY KEY,
        FriendlyName NVARCHAR(200)  NULL,
        XmlData      NVARCHAR(MAX)  NOT NULL,
        CreatedAtUtc DATETIME2(7)   NOT NULL CONSTRAINT DF_DataProtectionKeys_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_DataProtectionKeys_FriendlyName UNIQUE (FriendlyName)
    );
END
GO

/* ---------- ProductionSlipLogs ---------- */
IF OBJECT_ID(N'dbo.ProductionSlipLogs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProductionSlipLogs
    (
        Id              BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProductionSlipLogs PRIMARY KEY,
        UserId          INT            NOT NULL,
        ItemCode        NVARCHAR(100)  NOT NULL,
        SlipDate        DATE           NOT NULL,
        Warehouse       NVARCHAR(50)   NOT NULL,
        Quantity        DECIMAL(18,4)  NOT NULL,
        RawQrPayload    NVARCHAR(500)  NULL,
        IsSuccess       BIT            NOT NULL,
        LogoSlipNo      NVARCHAR(50)   NULL,
        LogoResponseRaw NVARCHAR(MAX)  NULL,
        ErrorMessage    NVARCHAR(1000) NULL,
        CreatedAtUtc    DATETIME2(7)   NOT NULL CONSTRAINT DF_ProductionSlipLogs_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_ProductionSlipLogs_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (Id)
    );

    CREATE INDEX IX_ProductionSlipLogs_UserId ON dbo.ProductionSlipLogs (UserId);
    CREATE INDEX IX_ProductionSlipLogs_CreatedAtUtc ON dbo.ProductionSlipLogs (CreatedAtUtc DESC);
    CREATE INDEX IX_ProductionSlipLogs_IsSuccess_CreatedAtUtc ON dbo.ProductionSlipLogs (IsSuccess, CreatedAtUtc DESC);
END
GO

/* ---------- Default admin (password: Admin123!) ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, FullName, IsActive, Role)
    VALUES (N'admin',
            N'AQAAAAIAAYagAAAAEKspvQZkkiOC6dYjRVzFuhRnWtHtwRAO1sYZiZXjmR4W+j9Nl21GD+Gui702sVmW5A==',
            N'System Administrator', 1, 'Admin');
END
GO
