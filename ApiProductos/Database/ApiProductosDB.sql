-- =========================================
-- CREAR BASE DE DATOS
-- =========================================
CREATE DATABASE ApiProductosDB;
GO

USE ApiProductosDB;
GO

-- =========================================
-- TABLA: Categoria
-- =========================================
CREATE TABLE Categoria (
    IdCategoria INT PRIMARY KEY IDENTITY,
    Nombre VARCHAR(100) NOT NULL
);
GO

-- =========================================
-- TABLA: Producto
-- =========================================
CREATE TABLE Producto (
    IdProducto INT PRIMARY KEY IDENTITY,
    Nombre VARCHAR(100) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    IdCategoria INT NOT NULL,
    FOREIGN KEY (IdCategoria) REFERENCES Categoria(IdCategoria)
);
GO

-- =========================================
-- TABLA: Usuario (CON VALIDACIÓN DE ROL)
-- =========================================
CREATE TABLE Usuario (
    IdUsuario INT PRIMARY KEY IDENTITY,
    Username VARCHAR(50) UNIQUE NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    Rol VARCHAR(20) NOT NULL
        CHECK (Rol IN ('Admin', 'Usuario'))
);
GO

-- =========================================
-- DATOS INICIALES
-- =========================================
-- =========================================
-- INSERT DE CATEGORIAS
-- =========================================

INSERT INTO Categoria (Nombre)
VALUES
('Electrónica'),
('Ropa'),
('Alimentos'),
('Hogar'),
('Deportes'),
('Tecnología'),
('Videojuegos'),
('Oficina'),
('Accesorios'),
('Salud');
GO


-- =========================================
-- INSERT DE PRODUCTOS
-- =========================================

INSERT INTO Producto (Nombre, Precio, IdCategoria)
VALUES
('Laptop Gamer ASUS', 4500.00, 1),
('Mouse Logitech', 120.50, 1),
('Camisa Oversize', 89.90, 2),
('Arroz Costeño 5KG', 28.40, 3),
('Silla Gamer RGB', 850.00, 4),
('Balón Adidas', 150.00, 5),
('Monitor Samsung 27', 980.00, 6),
('PlayStation 5', 3200.00, 7),
('Teclado Mecánico Redragon', 240.00, 8),
('Smartwatch Xiaomi', 310.00, 9);
GO


-- =========================================
-- INSERT DE USUARIOS CON HASH DE CONTRASEÑA (CON ROL)
-- =========================================

INSERT INTO Usuario (Username, PasswordHash, Rol)
VALUES
(
    'admin',
    '03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4',
    'Admin'
),
(
    'sebastian',
    '03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4',
    'Admin'
),
(
    'carlos',
    '03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4',
    'Usuario'
),
(
    'maria',
    '03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4',
    'Usuario'
),
(
    'juan',
    '03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4',
    'Usuario'
),
(
    'ana',
    '03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4',
    'Usuario'
),
(
    'lucas',
    '03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4',
    'Usuario'
),
(
    'andres',
    '03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4',
    'Usuario'
),
(
    'valeria',
    '03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4',
    'Usuario'
),
(
    'david',
    '03AC674216F3E15C761EE1A5E255F067953623C8B388B4459E13F978D7C846F4',
    'Admin'
);
GO

-- =========================================
-- PROCEDIMIENTOS: PRODUCTOS
-- =========================================

CREATE PROCEDURE sp_ListarProductos
AS
BEGIN
    SELECT p.IdProducto, p.Nombre, p.Precio, p.IdCategoria, c.Nombre AS Categoria
    FROM Producto p
    INNER JOIN Categoria c ON p.IdCategoria = c.IdCategoria
END
GO

CREATE PROCEDURE sp_ObtenerProducto
    @IdProducto INT
AS
BEGIN
    SELECT * FROM Producto WHERE IdProducto = @IdProducto
END
GO

CREATE PROCEDURE sp_RegistrarProducto
    @Nombre VARCHAR(100),
    @Precio DECIMAL(10,2),
    @IdCategoria INT
AS
BEGIN
    INSERT INTO Producto (Nombre, Precio, IdCategoria)
    VALUES (@Nombre, @Precio, @IdCategoria)
END
GO

CREATE PROCEDURE sp_ActualizarProducto
    @IdProducto INT,
    @Nombre VARCHAR(100),
    @Precio DECIMAL(10,2),
    @IdCategoria INT
AS
BEGIN
    UPDATE Producto
    SET Nombre = @Nombre,
        Precio = @Precio,
        IdCategoria = @IdCategoria
    WHERE IdProducto = @IdProducto
END
GO

CREATE PROCEDURE sp_EliminarProducto
    @IdProducto INT
AS
BEGIN
    DELETE FROM Producto WHERE IdProducto = @IdProducto
END
GO

-- =========================================
-- PROCEDIMIENTOS: USUARIOS
-- =========================================

CREATE PROCEDURE sp_ListarUsuarios
AS
BEGIN
    SELECT IdUsuario, Username, Rol FROM Usuario
END
GO

CREATE PROCEDURE sp_ObtenerUsuario
    @Username VARCHAR(50)
AS
BEGIN
    SELECT * FROM Usuario WHERE Username = @Username
END
GO

CREATE PROCEDURE sp_RegistrarUsuario
    @Username VARCHAR(50),
    @PasswordHash VARCHAR(255),
    @Rol VARCHAR(20)
AS
BEGIN
    INSERT INTO Usuario (Username, PasswordHash, Rol)
    VALUES (@Username, @PasswordHash, @Rol)
END
GO

CREATE PROCEDURE sp_EliminarUsuario
    @IdUsuario INT
AS
BEGIN
    DELETE FROM Usuario WHERE IdUsuario = @IdUsuario
END
GO