-- Script de restauración tras ejecutar la prueba del Flujo Alternativo 0 del CU3 (test UC3_4_FA0_SinLibrosDisponibles).
-- Restablece a 10 la columna Stock de todos los registros de la tabla Libros
-- para que vuelvan a haber ejemplares disponibles y el resto de pruebas funcionales puedan ejecutarse con normalidad.
UPDATE [dbo].[Libros] SET [Stock]=10