-- 1. Crear la base de datos
CREATE DATABASE Ventas;

USE Ventas;

--2. Crear tabla Cliente
CREATE TABLE Cliente (
    idCliente INT NOT NULL,
    TipoCliente VARCHAR(20) NOT NULL, -- 'Nacional' o 'Internacional'
    CONSTRAINT PK_Cliente PRIMARY KEY (idCliente),
    CONSTRAINT CK_TipoCliente CHECK (TipoCliente IN ('Nacional','Internacional'))
);


-- 3. Crear tabla Ejecutivo
CREATE TABLE Ejecutivo (
    idEjecutivo   INT NOT NULL,
    Nombre        VARCHAR(100) NOT NULL,
    CONSTRAINT PK_Ejecutivo PRIMARY KEY (idEjecutivo)
);

-- 4. Crear tabla Pasaje
CREATE TABLE Pasaje (
    idPasaje INT NOT NULL,
    PrecioUnitario INT NOT NULL, -- Incluye IVA
    Estado VARCHAR(20) NOT NULL, -- 'Vendido', 'Reservado', 'Cancelado'
    idCliente INT NOT NULL,
    idEjecutivo INT NOT NULL,
    CONSTRAINT PK_Pasaje PRIMARY KEY (idPasaje),
    CONSTRAINT FK_Pasaje_Cliente FOREIGN KEY (idCliente) REFERENCES Cliente(idCliente),
    CONSTRAINT FK_Pasaje_Ejecutivo FOREIGN KEY (idEjecutivo) REFERENCES Ejecutivo(idEjecutivo),
    CONSTRAINT CK_Estado CHECK (Estado IN ('Vendido','Reservado','Cancelado'))
);

-- 5. Insertar datos de ejemplo en Cliente
INSERT INTO Cliente (idCliente, TipoCliente)
VALUES 
(1, 'Internacional'),
(2, 'Nacional'),
(3, 'Internacional'),
(4, 'Nacional'),
(5, 'Nacional'),
(6, 'Nacional'),
(7, 'Internacional'),
(8, 'Nacional'),
(9, 'Internacional'),
(10, 'Internacional'),
(11, 'Internacional'),
(12, 'Nacional'),
(13, 'Internacional'),
(14, 'Internacional'),
(15, 'Nacional'),
(16, 'Nacional'),
(17, 'Internacional'),
(18, 'Nacional'),
(19, 'Internacional'),
(20, 'Internacional'),
(21, 'Nacional'),
(22, 'Internacional'),
(23, 'Internacional'),
(24, 'Nacional'),
(25, 'Nacional'),
(26, 'Internacional'),
(27, 'Internacional'),
(28, 'Nacional'),
(29, 'Internacional'),
(30, 'Nacional'),
(31, 'Internacional'),
(32, 'Nacional'),
(33, 'Internacional'),
(34, 'Nacional'),
(35, 'Nacional'),
(36, 'Nacional'),
(37, 'Internacional'),
(38, 'Nacional'),
(39, 'Internacional'),
(40, 'Internacional'),
(41, 'Internacional'),
(42, 'Nacional'),
(43, 'Internacional'),
(44, 'Internacional'),
(45, 'Nacional'),
(46, 'Nacional'),
(47, 'Internacional'),
(48, 'Nacional'),
(49, 'Internacional'),
(50, 'Internacional'),
(51, 'Nacional'),
(52, 'Internacional'),
(53, 'Internacional'),
(54, 'Nacional'),
(55, 'Nacional'),
(56, 'Internacional'),
(57, 'Internacional'),
(58, 'Nacional'),
(59, 'Internacional'),
(60, 'Nacional');


-- 6. Insertar datos de ejemplo en Ejecutivo
INSERT INTO Ejecutivo (idEjecutivo, Nombre)
VALUES
(1, 'Carlos Soto'),
(2, 'Fernanda Rivas');

-- 7. Insertar datos de ejemplo en Pasaje
INSERT INTO Pasaje (idPasaje, PrecioUnitario, Estado, idCliente, idEjecutivo)
VALUES
(1, 37815, 'Vendido', 1,  1),   
(2, 50420, 'Reservado', 2,  2), 
(3, 29412, 'Vendido', 3,  1),   
(4, 84034, 'Cancelado', 4,  2),  
(5, 62605, 'Vendido', 5,  2),
(6, 45000, 'Reservado', 6,  1),
(7, 95000, 'Cancelado', 7,  2),
(8, 70000, 'Vendido', 8,  1),
(9, 210000, 'Vendido', 9,  1),
(10, 180000, 'Reservado', 10, 1);

-- 8. Consultar datos
SELECT * FROM Ejecutivo;
SELECT * FROM Pasaje;
SELECT * FROM Cliente;
