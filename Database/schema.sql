-- Create Database if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'LibraryDB')
BEGIN
    CREATE DATABASE LibraryDB;
END
GO

USE LibraryDB;
GO

-- Create Usuarios Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Usuarios')
BEGIN
    CREATE TABLE Usuarios (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Telefono NVARCHAR(20) NULL,
        Direccion NVARCHAR(200) NULL,
        FechaRegistro DATETIME DEFAULT GETDATE()
    );
END
GO

-- Create Libros Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Libros')
BEGIN
    CREATE TABLE Libros (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Titulo NVARCHAR(200) NOT NULL,
        Autor NVARCHAR(100) NOT NULL,
        FechaPublicacion DATE NULL,
        FechaRegistro DATETIME DEFAULT GETDATE()
    );
END
GO

-- Create Prestamos Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Prestamos')
BEGIN
    CREATE TABLE Prestamos (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UsuarioId INT NOT NULL,
        LibroId INT NOT NULL,
        FechaPrestamo DATETIME DEFAULT GETDATE(),
        FechaDevolucion DATETIME NULL,
        FechaRegistro DATETIME DEFAULT GETDATE(),
        CONSTRAINT FK_Prestamos_Usuarios FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id),
        CONSTRAINT FK_Prestamos_Libros FOREIGN KEY (LibroId) REFERENCES Libros(Id)
    );
END
GO
