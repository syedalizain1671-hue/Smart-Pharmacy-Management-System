CREATE DATABASE SmartPharmacyDB;
GO

USE SmartPharmacyDB;
GO

-- =========================================================
-- 1. PARENT / MASTER TABLES (No Foreign Keys)
-- =========================================================

-- SOHAIL: Users
CREATE TABLE Users (
    UserID       INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role         VARCHAR(20)   NOT NULL CHECK (Role IN ('Admin', 'Pharmacist')),
    IsActive     BIT           NOT NULL DEFAULT 1,
    CreatedAt    DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);
--- ==========================================================
-- OTPVERIFICATION
--- ===========================================================
IF OBJECT_ID('dbo.OtpVerifications', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.OtpVerifications (
        OtpID          INT IDENTITY(1,1) PRIMARY KEY,
        UserID         INT           NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserID),
        Email          NVARCHAR(120) NOT NULL,
        OtpCode        VARCHAR(64)   NOT NULL,
        ExpiresAt      DATETIME2     NOT NULL,
        IsUsed         BIT           NOT NULL DEFAULT 0,
        FailedAttempts INT           NOT NULL DEFAULT 0,
        CreatedAt      DATETIME2     NOT NULL DEFAULT SYSDATETIME()
    );

    CREATE NONCLUSTERED INDEX IX_OtpVerifications_User_Created
        ON dbo.OtpVerifications (UserID, CreatedAt DESC);
END
GO

ALTER TABLE Users
ADD Email NVARCHAR(120) NULL;

-- ALI ZAIN: Categories
CREATE TABLE Categories (
    CategoryID   INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(80)  NOT NULL UNIQUE,
    Description  NVARCHAR(250) NULL
);

-- SOHAIL: Suppliers
CREATE TABLE Suppliers (
    SupplierID    INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName  NVARCHAR(120) NOT NULL,
    ContactPerson NVARCHAR(100) NULL,
    Phone         NVARCHAR(25)  NOT NULL,
    Email         NVARCHAR(120) NULL,
    Address       NVARCHAR(250) NULL,
    IsActive      BIT           NOT NULL DEFAULT 1
);

-- AHMAD: Customers
CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    FullName   NVARCHAR(120) NOT NULL,
    Phone      NVARCHAR(25)  NULL,
    Email      NVARCHAR(120) NULL,
    Address    NVARCHAR(250) NULL,
    CreatedAt  DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);

-- =========================================================
-- 2. ALI ZAIN: MEDICINES & BATCHES
-- =========================================================

CREATE TABLE Medicines (
    MedicineID   INT IDENTITY(1,1) PRIMARY KEY,
    CategoryID   INT           NOT NULL FOREIGN KEY REFERENCES Categories(CategoryID),
    MedicineName NVARCHAR(150) NOT NULL,
    GenericName  NVARCHAR(150) NULL,
    Manufacturer NVARCHAR(120) NULL,
    Strength     NVARCHAR(50)  NULL,
    DosageForm   NVARCHAR(40)  NOT NULL,
    Unit         NVARCHAR(20)  NOT NULL,
    ReorderLevel INT           NOT NULL DEFAULT 0,
    IsActive     BIT           NOT NULL DEFAULT 1
);

CREATE TABLE MedicineBatches (
    BatchID         INT IDENTITY(1,1) PRIMARY KEY,
    MedicineID      INT           NOT NULL FOREIGN KEY REFERENCES Medicines(MedicineID),
    BatchNumber     NVARCHAR(60)  NOT NULL,
    ExpiryDate      DATE          NOT NULL,
    CurrentQuantity INT           NOT NULL CHECK (CurrentQuantity >= 0),
    SellingPrice    DECIMAL(10,2) NOT NULL,
    IsRecalled      BIT           NOT NULL DEFAULT 0,
    CONSTRAINT UQ_MedicineBatches_Medicine_Batch UNIQUE (MedicineID, BatchNumber)
);

CREATE TABLE StockAlerts (
    AlertID    INT IDENTITY(1,1) PRIMARY KEY,
    MedicineID INT           NOT NULL FOREIGN KEY REFERENCES Medicines(MedicineID),
    BatchID    INT           NULL     FOREIGN KEY REFERENCES MedicineBatches(BatchID),
    AlertType  VARCHAR(20)   NOT NULL CHECK (AlertType IN ('LowStock', 'NearExpiry', 'Expired')),
    Message    NVARCHAR(250) NOT NULL,
    CreatedAt  DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    IsResolved BIT           NOT NULL DEFAULT 0
);

-- =========================================================
-- 3. SOHAIL: PURCHASES & PURCHASE DETAILS
-- =========================================================

CREATE TABLE Purchases (
    PurchaseID   INT IDENTITY(1,1) PRIMARY KEY,
    SupplierID   INT           NOT NULL FOREIGN KEY REFERENCES Suppliers(SupplierID),
    UserID       INT           NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    PurchaseDate DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    InvoiceNo    NVARCHAR(50)  NOT NULL,
    TotalAmount  DECIMAL(12,2) NOT NULL,
    Status       VARCHAR(20)   NOT NULL CHECK (Status IN ('Draft', 'Completed', 'Cancelled'))
);

CREATE TABLE PurchaseDetails (
    PurchaseDetailID INT IDENTITY(1,1) PRIMARY KEY,
    PurchaseID       INT           NOT NULL FOREIGN KEY REFERENCES Purchases(PurchaseID),
    BatchID          INT           NOT NULL FOREIGN KEY REFERENCES MedicineBatches(BatchID),
    Quantity         INT           NOT NULL CHECK (Quantity > 0),
    UnitCost         DECIMAL(10,2) NOT NULL,
    LineTotal        DECIMAL(12,2) NOT NULL
);

-- =========================================================
-- 4. AHMAD: SALES, SALE DETAILS & WASTE PREDICTIONS
-- =========================================================

CREATE TABLE Sales (
    SaleID        INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID    INT           NULL     FOREIGN KEY REFERENCES Customers(CustomerID),
    UserID        INT           NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    SaleDate      DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    InvoiceNo     NVARCHAR(50)  NOT NULL UNIQUE,
    Subtotal      DECIMAL(12,2) NOT NULL,
    Discount      DECIMAL(10,2) NOT NULL DEFAULT 0,
    TotalAmount   DECIMAL(12,2) NOT NULL,
    PaymentMethod VARCHAR(20)   NOT NULL CHECK (PaymentMethod IN ('Cash', 'Card', 'Other'))
);

CREATE TABLE SaleDetails (
    SaleDetailID INT IDENTITY(1,1) PRIMARY KEY,
    SaleID       INT           NOT NULL FOREIGN KEY REFERENCES Sales(SaleID),
    BatchID      INT           NOT NULL FOREIGN KEY REFERENCES MedicineBatches(BatchID),
    Quantity     INT           NOT NULL CHECK (Quantity > 0),
    UnitPrice    DECIMAL(10,2) NOT NULL,
    LineTotal    DECIMAL(12,2) NOT NULL
);

CREATE TABLE WastePredictions (
    PredictionID    INT IDENTITY(1,1) PRIMARY KEY,
    BatchID         INT           NOT NULL FOREIGN KEY REFERENCES MedicineBatches(BatchID),
    PredictionDate  DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    CurrentQuantity INT           NOT NULL,
    AvgDailySales   DECIMAL(10,2) NOT NULL,
    DaysToExpiry    INT           NOT NULL,
    ExpectedSales   DECIMAL(10,2) NOT NULL,
    ExpectedWastage DECIMAL(10,2) NOT NULL,
    EstimatedLoss   DECIMAL(12,2) NOT NULL,
    Recommendation  NVARCHAR(400) NULL
);

-- =========================================================
-- 5. HASEEB: RECALLS & RECALL AFFECTED CUSTOMERS
-- =========================================================

CREATE TABLE Recalls (
    RecallID        INT IDENTITY(1,1) PRIMARY KEY,
    BatchID         INT           NOT NULL FOREIGN KEY REFERENCES MedicineBatches(BatchID),
    RecallDate      DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    Reason          NVARCHAR(300) NOT NULL,
    Status          VARCHAR(20)   NOT NULL CHECK (Status IN ('Open', 'InProgress', 'Closed')),
    Notes           NVARCHAR(400) NULL,
    CreatedByUserID INT           NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    CONSTRAINT UQ_Recalls_BatchID UNIQUE (BatchID)
);

CREATE TABLE RecallAffectedCustomers (
    RecallCustomerID INT IDENTITY(1,1) PRIMARY KEY,
    RecallID         INT         NOT NULL FOREIGN KEY REFERENCES Recalls(RecallID),
    SaleDetailID     INT         NOT NULL FOREIGN KEY REFERENCES SaleDetails(SaleDetailID),
    ContactStatus    VARCHAR(20) NOT NULL CHECK (ContactStatus IN ('NotContacted', 'Contacted', 'NoDetails')),
    IdentifiedAt     DATETIME2   NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT UQ_RecallAffectedCustomers_Recall_SaleDetail UNIQUE (RecallID, SaleDetailID)
);
GO

-- =========================================================
-- 6. STARTER SEED DATA (So all 4 members can test right away)
-- =========================================================

-- Default Login Accounts (Password for both is: 1234, stored as SHA-256 hash)
INSERT INTO Users (FullName, Username, PasswordHash, Role) VALUES
('System Admin', 'admin', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '1234'), 2), 'Admin'),
('Duty Pharmacist', 'pharmacist', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '1234'), 2), 'Pharmacist');

INSERT INTO Categories (CategoryName, Description) VALUES
('Tablet', 'Oral solid tablets'),
('Capsule', 'Oral capsules'),
('Syrup', 'Liquid oral medicines'),
('Injection', 'Injectable medicines');

INSERT INTO Medicines (CategoryID, MedicineName, GenericName, Manufacturer, Strength, DosageForm, Unit, ReorderLevel) VALUES
(1, 'Panadol', 'Paracetamol', 'GSK', '500 mg', 'Tablet', 'Strip', 20),
(1, 'Augmentin', 'Amoxicillin + Clavulanate', 'GSK', '625 mg', 'Tablet', 'Strip', 15),
(3, 'Calpol', 'Paracetamol', 'GSK', '120 mg/5ml', 'Syrup', 'Bottle', 10);

INSERT INTO MedicineBatches (MedicineID, BatchNumber, ExpiryDate, CurrentQuantity, SellingPrice) VALUES
(1, 'BN-PAN-01', '2027-10-30', 100, 35.00),
(2, 'BN-AUG-01', '2027-06-15', 40, 320.00),
(3, 'BN-CAL-01', DATEADD(DAY, 18, GETDATE()), 8, 140.00); -- Low-stock & near-expiry test batch

INSERT INTO Suppliers (SupplierName, ContactPerson, Phone, Email, Address) VALUES
('MediCare Distributors', 'Kamran Ali', '0300-1112233', 'sales@medicare.pk', 'Lahore');

INSERT INTO Customers (FullName, Phone) VALUES
('Walk-in Customer', NULL),
('Bilal Ahmed', '0300-1234567');
GO