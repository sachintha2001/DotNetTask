/*
  DotNetTaskDB — create tables and optional seed data (SQL Server / LocalDB).
  Adjust database name to match ConnectionStrings:DefaultConnection in appsettings.json.
*/

USE master;
GO

IF DB_ID(N'DotNetTaskDB') IS NULL
    CREATE DATABASE DotNetTaskDB;
GO

USE DotNetTaskDB;
GO

/* Users — refresh token stored here for cookie + DB session flow */
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        Id INT IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        Username NVARCHAR(MAX) NOT NULL,
        Password NVARCHAR(MAX) NOT NULL,
        RefreshToken NVARCHAR(MAX) NULL,
        RefreshTokenExpiryTime DATETIME2 NULL
    );
END
GO

/* Dashboard sample data */
IF OBJECT_ID(N'dbo.DashboardData', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DashboardData (
        Id INT IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        Title NVARCHAR(MAX) NOT NULL,
        Description NVARCHAR(MAX) NOT NULL
    );
END
GO

/* UserSessions — DB-only token/session storage */
IF OBJECT_ID(N'dbo.UserSessions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserSessions (
        Id INT IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        UserId INT NOT NULL,
        SessionIdHash NVARCHAR(256) NOT NULL,
        AccessTokenJwt NVARCHAR(MAX) NOT NULL,
        AccessTokenExpiryTime DATETIME2 NOT NULL,
        RefreshToken NVARCHAR(MAX) NOT NULL,
        RefreshTokenExpiryTime DATETIME2 NOT NULL,
        IsRevoked BIT NOT NULL CONSTRAINT DF_UserSessions_IsRevoked DEFAULT (0),
        CreatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_UserSessions_CreatedAtUtc DEFAULT (SYSUTCDATETIME()),
        UpdatedAtUtc DATETIME2 NOT NULL CONSTRAINT DF_UserSessions_UpdatedAtUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_UserSessions_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users(Id)
    );

    CREATE UNIQUE INDEX IX_UserSessions_SessionIdHash ON dbo.UserSessions(SessionIdHash);
END
GO

/* Optional: seed a user (plain text password — replace with hashed passwords in production) */
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'demo')
BEGIN
    INSERT INTO dbo.Users (Username, Password)
    VALUES (N'demo', N'demo1234');
END
GO

/* Optional: seed dashboard rows */
IF NOT EXISTS (SELECT 1 FROM dbo.DashboardData)
BEGIN
    INSERT INTO dbo.DashboardData (Title, Description)
    VALUES
        (N'Welcome', N'Secured data from the API.'),
        (N'Session', N'Access and refresh tokens are stored in UserSessions. Browser stores only session_id cookie.');
END
GO

/* Useful queries: list users (no passwords in logs in production) */
-- SELECT Id, Username FROM dbo.Users;

/* Invalidate all sessions for a user */
-- UPDATE dbo.UserSessions SET IsRevoked = 1, UpdatedAtUtc = SYSUTCDATETIME()
-- WHERE UserId = (SELECT TOP 1 Id FROM dbo.Users WHERE Username = N'demo');
