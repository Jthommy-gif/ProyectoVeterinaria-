
USE VeterinariaDB;
GO

-- 1. Enlazar Animales con ClientePropietario
IF COL_LENGTH('dbo.Animales', 'IdCliente') IS NULL
BEGIN
    ALTER TABLE dbo.Animales
    ADD IdCliente INT NULL;
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_Animales_ClientePropietario'
)
BEGIN
    ALTER TABLE dbo.Animales
    ADD CONSTRAINT FK_Animales_ClientePropietario
        FOREIGN KEY (IdCliente) REFERENCES dbo.ClientePropietario(IdCliente);
END
GO

-- 2. Enlazar CitasMedicas con Animales
IF COL_LENGTH('dbo.CitasMedicas', 'IdAnimal') IS NULL
BEGIN
    ALTER TABLE dbo.CitasMedicas
    ADD IdAnimal INT NULL;
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_CitasMedicas_Animales'
)
BEGIN
    ALTER TABLE dbo.CitasMedicas
    ADD CONSTRAINT FK_CitasMedicas_Animales
        FOREIGN KEY (IdAnimal) REFERENCES dbo.Animales(IdAnimal);
END
GO