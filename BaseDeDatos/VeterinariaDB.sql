-- =================================================================
-- CREACIÓN Y CONFIGURACIÓN DE LA BASE DE DATOS: VeterinariaDB
-- =================================================================
CREATE DATABASE VeterinariaDB;
GO

USE VeterinariaDB;
GO

-- =================================================================
-- 1. TABLA: CATEGORIA (Especies / Categorías de animales)
-- =================================================================
CREATE TABLE Categoria(
    IdEspecie INT IDENTITY(1,1) PRIMARY KEY,
    nombreCategoria VARCHAR(50) NOT NULL UNIQUE
);
GO

-- =================================================================
-- 2. TABLA: CLIENTE PROPIETARIO
-- =================================================================
CREATE TABLE ClientePropietario(
    IdCliente INT IDENTITY(1,1) PRIMARY KEY,
    Identificacion VARCHAR(20) NOT NULL UNIQUE,
    nombre VARCHAR(80) NOT NULL,
    telefono VARCHAR(20),
    correo VARCHAR(80),
    direccion VARCHAR(150),
    fechaRegistro DATETIME DEFAULT GETDATE()
);
GO

-- =================================================================
-- 3. TABLA: ANIMALES (Mascotas)
-- =================================================================
CREATE TABLE Animales(
    IdAnimal INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    IdEspecie INT REFERENCES Categoria(IdEspecie),
    sexo VARCHAR(15),
    raza VARCHAR(50),
    edad INT,
    peso FLOAT,
    color VARCHAR(30),
    fechaNacimiento DATE,
    estadoSalud BIT -- 1 = Estable/Sano, 0 = Crítico
);
GO

-- =================================================================
-- 4. TABLA: VETERINARIOS (Personal médico)
-- =================================================================
CREATE TABLE Veterinarios(
    IdVeterinario INT IDENTITY(1,1) PRIMARY KEY,
    IdCodigoVeterinario VARCHAR(20) NOT NULL UNIQUE,
    nombre VARCHAR(80) NOT NULL,
    especialidad VARCHAR(50),
    horario VARCHAR(50),
    anhosExperiencia INT,
    salario DECIMAL(10,2),
    telefono VARCHAR(20),
    correo VARCHAR(80)
);
GO

-- =================================================================
-- 5. TABLA: INVENTARIO Y MEDICAMENTOS
-- =================================================================
CREATE TABLE Medicamentos(
    IdMedicamento INT IDENTITY(1,1) PRIMARY KEY,
    nombreMedicamento VARCHAR(80) NOT NULL,
    laboratorioFabricante VARCHAR(80)
);
GO

CREATE TABLE Inventario(
    IdInventario INT IDENTITY(1,1) PRIMARY KEY,
    IdMedicamento INT REFERENCES Medicamentos(IdMedicamento),
    cantidadDisponible INT NOT NULL,
    fechaVencimiento DATE,
    dosis INT
);
GO

-- =================================================================
-- 6. TABLA: DIAGNOSTICOS Y TRATAMIENTOS
-- =================================================================
CREATE TABLE Diagnosticos(
    IdTratamiento INT IDENTITY(1,1) PRIMARY KEY,
    IdAnimal INT REFERENCES Animales(IdAnimal),
    tratamientoEspecial VARCHAR(100),
    nombreMedicamento VARCHAR(80),
    controlPeriodico VARCHAR(50),
    nombreTratamineto VARCHAR(100),
    precioTratamiento DECIMAL(10,2),
    descripTratamiento TEXT,
    duracionTratamiento INT, -- en días
    observaciones TEXT
);
GO

-- =================================================================
-- 7. TABLA: CITAS MÉDICAS
-- =================================================================
CREATE TABLE CitasMedicas(
    IdCita INT IDENTITY(1,1) PRIMARY KEY,
    IdCodigoVeterinario VARCHAR(20) REFERENCES Veterinarios(IdCodigoVeterinario),
    IdTratamiento INT REFERENCES Diagnosticos(IdTratamiento),
    fecha DATE NOT NULL,
    hora TIME NOT NULL,
    motivoConsulta VARCHAR(150),
    estadoCita BIT -- 1 = Activa/Programada, 0 = Cancelada
);
GO

-- =================================================================
-- 8. TABLAS DE VENTAS Y FACTURACIÓN
-- =================================================================
CREATE TABLE Venta(
    IdVenta INT IDENTITY(1,1) PRIMARY KEY,
    IdCodigoVeterinario VARCHAR(20) REFERENCES Veterinarios(IdCodigoVeterinario),
    IdCliente INT REFERENCES ClientePropietario(IdCliente),
    fecha DATETIME DEFAULT GETDATE(),
    metodoPago VARCHAR(30),
    subtotal DECIMAL(10,2),
    impuesto DECIMAL(10,2),
    descuento DECIMAL(10,2) DEFAULT 0,
    total DECIMAL(10,2)
);
GO

CREATE TABLE LineaVenta(
    IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
    IdVenta INT REFERENCES Venta(IdVenta),
    IdAnimal INT REFERENCES Animales(IdAnimal), 
    cantidad INT NOT NULL,
    totalLinea DECIMAL(10,2)
);
Go

-- =================================================================
--  DATOS DE PRUEBA: CATEGORÍAS (Especies)
-- =================================================================
INSERT INTO Categoria (nombreCategoria) VALUES 
('Canino'),
('Felino'),
('Exótico');
GO

-- =================================================================
-- 2. DATOS DE PRUEBA: CLIENTES (Propietarios / Personas)
-- =================================================================
INSERT INTO ClientePropietario (Identificacion, nombre, telefono, correo, direccion) VALUES 
('101230456', 'Ana María Torres', '8301-1122', 'atorres@gmail.com', 'San José, Sabana'),
('204560789', 'Luis Fernando Castro', '8402-3344', 'lcastro@yahoo.com', 'Alajuela, Centro'),
('307890123', 'Carla Montero Rojas', '8503-5566', 'cmontero@hotmail.com', 'Heredia, San Francisco');
GO

-- =================================================================
-- 3. DATOS DE PRUEBA: ANIMALES (Mascotas de los clientes)
-- =================================================================
-- Nota: IdEspecie 1=Canino, 2=Felino, 3=Exótico
INSERT INTO Animales (nombre, IdEspecie, sexo, raza, edad, peso, color, fechaNacimiento, estadoSalud) VALUES 
('Firulais', 1, 'Macho', 'Golden Retriever', 3, 28.5, 'Dorado', '2023-01-15', 1),
('Michi', 2, 'Hembra', 'Siamés', 2, 4.2, 'Beige/Café', '2024-05-10', 1),
('Kiko', 3, 'Macho', 'Iguana Verde', 1, 1.5, 'Verde', '2025-02-20', 1);
GO

-- =================================================================
-- 4. DATOS DE PRUEBA: DIAGNÓSTICOS Y TRATAMIENTOS
-- =================================================================
INSERT INTO Diagnosticos (IdAnimal, tratamientoEspecial, nombreMedicamento, controlPeriodico, nombreTratamineto, precioTratamiento, descripTratamiento, duracionTratamiento, observaciones) VALUES 
(1, 'Ninguno', 'Amoxicilina', 'Mensual', 'Limpieza y Antibiótico', 25.00, 'Infección leve en la piel por alergia estacional.', 7, 'Revisar evolución en una semana.'),
(2, 'Control de peso', 'Desparasitante X', 'Anual', 'Desparasitación general', 15.00, 'Aplicación de dosis preventiva.', 1, 'Paciente en buen estado.'),
(3, 'Calcio extra', 'Suplemento Vitamínico', 'Trimestral', 'Revisión de escamas', 20.00, 'Deficiencia leve de calcio.', 15, 'Mejorar iluminación UVB.');
GO

-- =================================================================
-- 5. DATOS DE PRUEBA: CITAS MÉDICAS
-- =================================================================
INSERT INTO CitasMedicas (IdCodigoVeterinario, IdTratamiento, fecha, hora, motivoConsulta, estadoCita) VALUES 
('VET-001', 1, '2026-06-10', '09:00:00', 'Control por alergia en la piel', 1),
('VET-002', 2, '2026-06-11', '14:30:00', 'Vacunación y desparasitación', 1),
('VET-003', 3, '2026-06-12', '10:15:00', 'Revisión general de rutina', 1);
go