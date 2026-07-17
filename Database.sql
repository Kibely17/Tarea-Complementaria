-- ============================================================
--   PATIENT REGISTRY - Data Model (SQL Server)
-- ============================================================
--  Este script documenta el modelo de datos del proyecto.
--  El aplicativo usa Entity Framework Core (code-first) y crea
--  estas tablas automaticamente con Database.EnsureCreated(),
--  por lo que ejecutar este script es OPCIONAL (referencia /
--  creacion manual de la base de datos).
-- ============================================================

IF DB_ID('PatientRegistry') IS NULL
    CREATE DATABASE PatientRegistry;
GO

USE PatientRegistry;
GO

IF OBJECT_ID('dbo.Patients', 'U') IS NOT NULL
    DROP TABLE dbo.Patients;
GO

CREATE TABLE dbo.Patients
(
    Id         INT IDENTITY(1,1) NOT NULL,
    DocumentId NVARCHAR(20)      NOT NULL,
    FirstName  NVARCHAR(100)     NOT NULL,
    LastName   NVARCHAR(100)     NOT NULL,
    BirthDate  DATE              NOT NULL,
    Gender     NVARCHAR(20)      NULL,
    Phone      NVARCHAR(20)      NULL,
    Email      NVARCHAR(100)     NULL,
    Address    NVARCHAR(255)     NULL,
    CONSTRAINT PK_Patients PRIMARY KEY (Id),
    CONSTRAINT UQ_Patients_DocumentId UNIQUE (DocumentId)
);
GO

-- Datos de ejemplo
INSERT INTO dbo.Patients (DocumentId, FirstName, LastName, BirthDate, Gender, Phone, Email, Address) VALUES
    ('001-1990-A', 'Ana', 'Martinez', '1990-05-14', 'Female', '809-555-0101', 'ana@example.com', 'Santo Domingo'),
    ('002-1985-B', 'Luis', 'Perez', '1985-11-02', 'Male', '809-555-0102', 'luis@example.com', 'Santiago');
GO
