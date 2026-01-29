-- Script para agregar la columna Imagen a la tabla Videojuego
-- Este script es compatible con SQL Server

USE [GGS]; -- Cambiar por el nombre de tu base de datos
GO

-- Verificar si la columna ya existe antes de agregarla
IF NOT EXISTS (
    SELECT * 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Videojuego' 
    AND COLUMN_NAME = 'Imagen'
)
BEGIN
    ALTER TABLE Videojuego
    ADD Imagen VARBINARY(MAX) NULL;
    
    PRINT 'Columna Imagen agregada exitosamente a la tabla Videojuego';
END
ELSE
BEGIN
    PRINT 'La columna Imagen ya existe en la tabla Videojuego';
END
GO
