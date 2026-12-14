USE VeterinariaDB;
GO

-- Insertar medicamentos de ejemplo si aún no existen
IF NOT EXISTS (SELECT 1 FROM dbo.Medicamentos WHERE nombreMedicamento = 'Amoxicilina')
    INSERT INTO dbo.Medicamentos (nombreMedicamento, laboratorioFabricante) VALUES ('Amoxicilina', 'Laboratorio VetCentral');

IF NOT EXISTS (SELECT 1 FROM dbo.Medicamentos WHERE nombreMedicamento = 'Desparasitante X')
    INSERT INTO dbo.Medicamentos (nombreMedicamento, laboratorioFabricante) VALUES ('Desparasitante X', 'AgroSalud');

IF NOT EXISTS (SELECT 1 FROM dbo.Medicamentos WHERE nombreMedicamento = 'Suplemento Vitamínico')
    INSERT INTO dbo.Medicamentos (nombreMedicamento, laboratorioFabricante) VALUES ('Suplemento Vitamínico', 'BioVida Animal');
GO

-- Insertar stock de ejemplo en Inventario si está vacío
IF NOT EXISTS (SELECT 1 FROM dbo.Inventario)
BEGIN
    INSERT INTO dbo.Inventario (IdMedicamento, cantidadDisponible, fechaVencimiento, dosis)
    SELECT IdMedicamento, 50, '2027-12-31', 1
    FROM dbo.Medicamentos
    WHERE nombreMedicamento = 'Amoxicilina';

    INSERT INTO dbo.Inventario (IdMedicamento, cantidadDisponible, fechaVencimiento, dosis)
    SELECT IdMedicamento, 35, '2027-08-15', 1
    FROM dbo.Medicamentos
    WHERE nombreMedicamento = 'Desparasitante X';

    INSERT INTO dbo.Inventario (IdMedicamento, cantidadDisponible, fechaVencimiento, dosis)
    SELECT IdMedicamento, 40, '2027-06-30', 2
    FROM dbo.Medicamentos
    WHERE nombreMedicamento = 'Suplemento Vitamínico';
END
GO