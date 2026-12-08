-- Script de preparación para el Flujo Alternativo 0 del CU3 (test UC3_4_FA0_SinLibrosDisponibles).
-- Actualiza a 0 la columna Stock de todos los registros de la tabla Libros
-- para simular que no hay libros disponibles para subastar en la base de datos.
UPDATE [dbo].[Libros] SET [Stock]=0