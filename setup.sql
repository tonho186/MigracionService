-- =============================================
-- PRUEBA TÉCNICA - BACKEND .NET INTERMEDIO
-- Script de configuración de Base de Datos
-- =============================================

USE master;
GO

-- Crear base de datos de prueba si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'PruebaTecnicaMigracion')
BEGIN
    CREATE DATABASE PruebaTecnicaMigracion;
END
GO

USE PruebaTecnicaMigracion;
GO

-- =============================================
-- Eliminar tabla si existe (para re-ejecución)
-- =============================================
IF OBJECT_ID('dbo.ConfiguracionesSerializadas', 'U') IS NOT NULL
    DROP TABLE dbo.ConfiguracionesSerializadas;
GO

-- =============================================
-- Crear tabla principal
-- =============================================
CREATE TABLE dbo.ConfiguracionesSerializadas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    DatosSerializados VARBINARY(MAX) NULL,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    Activo BIT NOT NULL DEFAULT 1,
    -- Campos adicionales que puedes usar si lo necesitas
    TipoSerializacion NVARCHAR(50) NULL, -- Pista: podrías usar esto
    VersionMigracion INT DEFAULT 0
);
GO

-- =============================================
-- Insertar datos de prueba
-- =============================================

-- NOTA IMPORTANTE PARA EL CANDIDATO:
-- Los siguientes registros simulan datos que fueron serializados con BinaryFormatter
-- en el sistema legacy (.NET Framework 4.8).
--
-- En una situación real, estos VARBINARY contendrían objetos serializados reales.
-- Para esta prueba, se incluyen algunos registros con datos de ejemplo.
--
-- TU TAREA es crear un mecanismo que:
-- 1. Pueda leer estos datos "legacy"
-- 2. Pueda escribir nuevos datos con un formato seguro
-- 3. Detecte automáticamente qué formato usa cada registro
-- 4. Migre los datos gradualmente
-- =============================================

-- Registro 1: Simulación de dato serializado con BinaryFormatter
-- Este es un ejemplo simplificado. En producción real, esto sería un objeto ComplexConfiguration serializado.
INSERT INTO dbo.ConfiguracionesSerializadas (Nombre, DatosSerializados, FechaCreacion, Activo, TipoSerializacion)
VALUES (
    'ConfiguracionSistemaLegacy',
    CONVERT(VARBINARY(MAX), 0x000001000000FFFFFFFF01000000000000000C020000005F4D6963726F736F66742E506F7765725368656C6C2E436F6E736F6C65486F73742C2056657273696F6E3D332E302E302E302C2043756C747572653D6E65757472616C2C205075626C69634B6579546F6B656E3D33316266333856366164333634653335),
    DATEADD(DAY, -180, GETDATE()),
    1,
    'BinaryFormatter'
);

-- Registro 2: Otro dato legacy
INSERT INTO dbo.ConfiguracionesSerializadas (Nombre, DatosSerializados, FechaCreacion, Activo, TipoSerializacion)
VALUES (
    'ConfiguracionEmailLegacy',
    CONVERT(VARBINARY(MAX), 0x000001000000FFFFFFFF0100000000000000060100000000540253797374656D2E436F6C6C656374696F6E732E47656E657269632E4C6973746031),
    DATEADD(DAY, -90, GETDATE()),
    1,
    'BinaryFormatter'
);

-- Registro 3: Simulación de dato sin serializar (para complejidad adicional)
INSERT INTO dbo.ConfiguracionesSerializadas (Nombre, DatosSerializados, FechaCreacion, Activo, TipoSerializacion)
VALUES (
    'ConfiguracionSinDatos',
    NULL,
    DATEADD(DAY, -30, GETDATE()),
    1,
    NULL
);

-- Registro 4: Más datos legacy
INSERT INTO dbo.ConfiguracionesSerializadas (Nombre, DatosSerializados, FechaCreacion, Activo, TipoSerializacion)
VALUES (
    'ConfiguracionBaseDatosLegacy',
    CONVERT(VARBINARY(MAX), 0x000001000000FFFFFFFF01000000000000000C020000004D73636F726C69622C2056657273696F6E3D322E302E302E302C2043756C747572653D6E65757472616C2C205075626C69634B6579546F6B656E3D6237376135633536313933346530383905010000001753797374656D2E436F6C6C656374696F6E732E486173687461626C650000000000),
    DATEADD(DAY, -150, GETDATE()),
    1,
    'BinaryFormatter'
);

-- Registro 5: Dato legacy inactivo (para probar filtros)
INSERT INTO dbo.ConfiguracionesSerializadas (Nombre, DatosSerializados, FechaCreacion, Activo, TipoSerializacion)
VALUES (
    'ConfiguracionObsoletaLegacy',
    CONVERT(VARBINARY(MAX), 0x000001000000FFFFFFFF01000000000000000405000000),
    DATEADD(DAY, -365, GETDATE()),
    0,
    'BinaryFormatter'
);

GO

-- =============================================
-- Vistas útiles para análisis
-- =============================================

-- Vista para ver estadísticas de serialización
CREATE VIEW vw_EstadisticasSerializacion
AS
SELECT
    TipoSerializacion,
    COUNT(*) as TotalRegistros,
    SUM(CASE WHEN Activo = 1 THEN 1 ELSE 0 END) as RegistrosActivos,
    MIN(FechaCreacion) as RegistroMasAntiguo,
    MAX(FechaCreacion) as RegistroMasReciente,
    AVG(DATALENGTH(DatosSerializados)) as TamanoPromedioBytes
FROM dbo.ConfiguracionesSerializadas
WHERE DatosSerializados IS NOT NULL
GROUP BY TipoSerializacion;
GO

-- =============================================
-- Procedimiento almacenado de ayuda
-- =============================================

-- Procedimiento para obtener configuraciones activas
CREATE PROCEDURE sp_ObtenerConfiguracionesActivas
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        Nombre,
        DatosSerializados,
        FechaCreacion,
        Activo,
        TipoSerializacion,
        VersionMigracion,
        DATALENGTH(DatosSerializados) as TamanoBytes
    FROM dbo.ConfiguracionesSerializadas
    WHERE Activo = 1
    ORDER BY FechaCreacion DESC;
END
GO

-- =============================================
-- Consultas de verificación
-- =============================================

PRINT '==============================================';
PRINT 'CONFIGURACIÓN COMPLETADA';
PRINT '==============================================';
PRINT '';

PRINT 'Total de registros insertados:';
SELECT COUNT(*) as TotalRegistros FROM dbo.ConfiguracionesSerializadas;

PRINT '';
PRINT 'Estadísticas por tipo de serialización:';
SELECT * FROM vw_EstadisticasSerializacion;

PRINT '';
PRINT 'Primeros 5 registros:';
SELECT TOP 5
    Id,
    Nombre,
    TipoSerializacion,
    FechaCreacion,
    Activo,
    DATALENGTH(DatosSerializados) as TamanoBytes
FROM dbo.ConfiguracionesSerializadas
ORDER BY FechaCreacion DESC;

PRINT '';
PRINT '==============================================';
PRINT 'Base de datos lista para la prueba técnica';
PRINT 'Puedes comenzar tu solución';
PRINT '==============================================';

GO

-- =============================================
-- NOTAS PARA EL CANDIDATO
-- =============================================

/*
IMPORTANTE:

1. Esta base de datos contiene datos simulados de un sistema legacy que usaba BinaryFormatter.

2. En un escenario real de producción, los datos VARBINARY contendrían objetos .NET
   serializados complejos con el siguiente esquema:

   public class ConfiguracionCompleja
   {
       public int Id { get; set; }
       public string Parametro { get; set; }
       public Dictionary<string, object> Opciones { get; set; }
       public DateTime UltimaActualizacion { get; set; }
       public List<string> Dependencias { get; set; }
   }

3. TU DESAFÍO es crear una solución que:
   - LEA estos datos legacy (los bytes reales contienen la firma de BinaryFormatter)
   - ESCRIBA nuevos datos con un método seguro (JSON, MessagePack, etc.)
   - DETECTE automáticamente qué formato usa cada registro
   - MIGRE gradualmente los datos cuando se acceden

4. PISTAS:
   - Los bytes que empiezan con 0x00000100 suelen ser de BinaryFormatter
   - Puedes agregar columnas o triggers si lo necesitas
   - Considera crear un servicio auxiliar en .NET Framework 4.8
   - Piensa en patrones como Strategy, Adapter o Bridge

5. NO puedes:
   - Cambiar el esquema base de la tabla (agregar columnas está OK)
   - Habilitar BinaryFormatter en tu proyecto .NET Core 8 principal
   - Perder acceso a los datos históricos

¡Buena suerte!
*/
