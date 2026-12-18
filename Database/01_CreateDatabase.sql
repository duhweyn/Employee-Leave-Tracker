CREATE DATABASE LeaveTrackerDb;
GO

USE LeaveTrackerDb;
GO

CREATE TABLE Accounts (
    AccountId          INT IDENTITY(1,1) PRIMARY KEY,
    Username           NVARCHAR(20)  NOT NULL UNIQUE,
    PasswordHash       NVARCHAR(200) NOT NULL,
    SecurityQuestion   NVARCHAR(200) NOT NULL,
    SecurityAnswerHash NVARCHAR(200) NOT NULL,
    Balance            INT NOT NULL DEFAULT 15
);

CREATE TABLE Employees (
    EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
    AccountId  INT NOT NULL
        REFERENCES Accounts(AccountId) ON DELETE CASCADE,
    Name       NVARCHAR(80)  NOT NULL,
    Email      NVARCHAR(120) NOT NULL DEFAULT '',
    JoinDate   DATE NOT NULL,
    CONSTRAINT UQ_Employees_Account_Name UNIQUE (AccountId, Name)
);

CREATE TABLE LeaveRequests (
    LeaveRequestId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId     INT NOT NULL
        REFERENCES Employees(EmployeeId) ON DELETE CASCADE,
    StartDate      DATE NOT NULL,
    Days           INT  NOT NULL CHECK (Days >= 1),
    LeaveType      NVARCHAR(20)  NOT NULL,
    Reason         NVARCHAR(500) NOT NULL DEFAULT ''
);
GO