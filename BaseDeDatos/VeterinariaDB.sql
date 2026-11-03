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
GO

-- =================================================================
-- 9. DATOS DE PRUEBA: DOCTORES INICIALES
-- =================================================================
INSERT INTO Veterinarios (IdCodigoVeterinario, nombre, especialidad, horario, anhosExperiencia, salario, telefono, correo) 
VALUES 
('VET-001', 'Dra. María Gómez', 'Caninos y Felinos', 'Lunes a Viernes 8am-4pm', 5, 850.00, '8811-2233', 'mgomez@veterinaria.com'),
('VET-002', 'Dr. Carlos Ramírez', 'Cirugía y Urgencias', 'Lunes a Sábado 1pm-9pm', 8, 1200.00, '8844-5566', 'cramirez@veterinaria.com'),
('VET-003', 'Dra. Sofía Vargas', 'Animales Exóticos', 'Martes a Sábado 8am-4pm', 3, 750.00, '8877-8899', 'svargas@veterinaria.com');
GO