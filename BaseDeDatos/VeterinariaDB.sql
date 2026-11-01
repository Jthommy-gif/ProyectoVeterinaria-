CREATE DATABASE VeterinariaDB;
GO

USE VeterinariaDB;
GO

-- =================================================================
-- 1. TABLA: CATEGORIA (Especies / Categorías de animales)
-- =================================================================
CREATE TABLE Categoria(
    IdEspecie INT IDENTITY PRIMARY KEY,
    nombreCategoria VARCHAR(50) NOT NULL UNIQUE
);

-- =================================================================
-- 2. TABLA: CLIENTE PROPIETARIO
-- =================================================================
CREATE TABLE ClientePropietario(
    IdCliente INT IDENTITY PRIMARY KEY,
    Identificacion VARCHAR(20) NOT NULL UNIQUE,
    nombre VARCHAR(80) NOT NULL,
    telefono VARCHAR(20),
    correo VARCHAR(80),
    direccion VARCHAR(150),
    fechaRegistro DATETIME DEFAULT GETDATE()
);

-- =================================================================
-- 3. TABLA: ANIMALES (Mascotas)
-- =================================================================
CREATE TABLE Animales(
    IdAnimal INT IDENTITY PRIMARY KEY,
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

-- =================================================================
-- 4. TABLA: VETERINARIOS (Personal médico)
-- =================================================================
CREATE TABLE Veterinarios(
    IdVeterinario INT IDENTITY PRIMARY KEY,
    IdCodigoVeterinario VARCHAR(20) NOT NULL UNIQUE,
    nombre VARCHAR(80) NOT NULL,
    especialidad VARCHAR(50),
    horario VARCHAR(50),
    anhosExperiencia INT,
    salario DECIMAL(10,2),
    telefono VARCHAR(20),
    correo VARCHAR(80)
);

-- =================================================================
-- 5. TABLA: INVENTARIO Y MEDICAMENTOS
-- =================================================================
CREATE TABLE Medicamentos(
    IdMedicamento INT IDENTITY PRIMARY KEY,
    nombreMedicamento VARCHAR(80) NOT NULL,
    laboratorioFabric vARCHAR(80) -- o laboratorioFabric
);

-- Nota: Si usas el nombre exacto de la columna del diagrama para laboratorio:
ALTER TABLE Medicamentos ADD laboratorioFabricante VARCHAR(80);

CREATE TABLE Inventario(
    IdInventario INT IDENTITY PRIMARY KEY,
    IdMedicamento INT REFERENCES Medicamentos(IdMedicamento),
    cantidadDisponible INT NOT NULL,
    fechaVencimiento DATE,
    dosis INT
);

-- =================================================================
-- 6. TABLA: DIAGNOSTICOS Y TRATAMIENTOS
-- =================================================================
CREATE TABLE Diagnosticos(
    IdTratamiento INT IDENTITY PRIMARY KEY,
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

-- =================================================================
-- 7. TABLA: CITAS MÉDICAS
-- =================================================================
CREATE TABLE CitasMedicas(
    IdCita INT IDENTITY PRIMARY KEY,
    IdCodigoVeterinario VARCHAR(20) REFERENCES Veterinarios(IdCodigoVeterinario),
    IdTratamiento INT REFERENCES Diagnosticos(IdTratamiento),
    fecha DATE NOT NULL,
    hora TIME NOT NULL,
    motivoConsulta VARCHAR(150),
    estadoCita BIT -- 1 = Activa/Programada, 0 = Cancelada
);

-- =================================================================
-- 8. TABLAS DE VENTAS Y FACTURACIÓN
-- =================================================================
CREATE TABLE Venta(
    IdVenta INT IDENTITY PRIMARY KEY,
    IdCodigoVeterinario VARCHAR(20) REFERENCES Veterinarios(IdCodigoVeterinario),
    IdCliente INT REFERENCES ClientePropietario(IdCliente),
    fecha DATETIME DEFAULT GETDATE(),
    metodoPago VARCHAR(30),
    subtotal DECIMAL(10,2),
    impuesto DECIMAL(10,2),
    descuento DECIMAL(10,2) DEFAULT 0,
    total DECIMAL(10,2)
);

CREATE TABLE LineaVenta(
    IdDetalle INT IDENTITY PRIMARY KEY,
    IdVenta INT REFERENCES Venta(IdVenta),
    IdAnimal INT REFERENCES Animales(IdAnimal), -- Opcional si la venta está ligada a un servicio de animal
    cantidad INT NOT NULL,
    totalLinea DECIMAL(10,2)
);
