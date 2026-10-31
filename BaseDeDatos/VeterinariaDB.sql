-- Crear la base de datos de la Veterinaria
CREATE DATABASE VeterinariaDB;
GO

USE VeterinariaDB;
GO

-- Tabla de ejemplo para la estructura inicial
CREATE TABLE Animales (
    IdAnimal VARCHAR(50) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Especie VARCHAR(50) NOT NULL,
    Raza VARCHAR(50) NOT NULL,
    Edad INT NOT NULL,
    Peso FLOAT NOT NULL,
    EstadoSalud BIT NOT NULL
);
GO

-- Insertar un registro de prueba
INSERT INTO Animales (IdAnimal, Nombre, Especie, Raza, Edad, Peso, EstadoSalud) 
VALUES ('MAS-001', 'Firulais', Canino, Poodle, 3, 8.5, 1);
GO
