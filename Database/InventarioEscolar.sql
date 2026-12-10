-- =============================================================
-- Base de datos: InventarioEscolar (SQL Server)
-- Sistema de Inventario de Materiales Escolares - CalculadoraWF
-- Ejecutar en SQL Server Management Studio o con:
--   sqlcmd -S localhost -E -i Database\InventarioEscolar.sql
-- =============================================================

IF DB_ID(N'InventarioEscolar') IS NULL
    CREATE DATABASE InventarioEscolar;
GO

USE InventarioEscolar;
GO

IF OBJECT_ID(N'dbo.Materials', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Materials
    (
        Id               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name             NVARCHAR(100)     NOT NULL,
        Description      NVARCHAR(MAX)     NOT NULL DEFAULT (''),
        Category         NVARCHAR(60)      NOT NULL,
        Brand            NVARCHAR(40)      NOT NULL,
        Quantity         INT               NOT NULL,
        MinimumExistence INT               NOT NULL,
        MaximumExistence INT               NOT NULL,
        BarCode          CHAR(12)          NOT NULL UNIQUE,
        AdmissionDate    DATE              NOT NULL,
        CONSTRAINT CK_Materials_Existence CHECK (MinimumExistence >= 0 AND MaximumExistence >= MinimumExistence),
        CONSTRAINT CK_Materials_Quantity  CHECK (Quantity >= 0 AND Quantity <= MaximumExistence)
    );
END
GO

-- Datos actuales
SET IDENTITY_INSERT dbo.Materials ON;

INSERT INTO dbo.Materials (Id, Name, Description, Category, Brand, Quantity, MinimumExistence, MaximumExistence, BarCode, AdmissionDate)
SELECT v.* FROM (VALUES
    (1, N'Lapiz',    N'Caja de lapices',         N'Papeleria y escritura',   N'Faber-Castell', 5,  5,  10, '123456789011', '2026-11-12'),
    (2, N'Pinturas', N'Pinturas profesionales',  N'Utiles de dibujo y arte', N'Staedtler',     10, 3,  13, '123456789012', '2026-11-12'),
    (3, N'l',        N'l',                       N'Higiene y cuidado',       N'Artesco',       2,  10, 15, '123456789123', '2026-11-29')
) AS v (Id, Name, Description, Category, Brand, Quantity, MinimumExistence, MaximumExistence, BarCode, AdmissionDate)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Materials m WHERE m.Id = v.Id);

SET IDENTITY_INSERT dbo.Materials OFF;
GO
