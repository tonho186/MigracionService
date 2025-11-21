Migración de Datos Legacy (.NET Framework 4.8 → .NET Core 8)

Este proyecto implementa una solución real y funcional para migrar un sistema legacy que almacenaba objetos serializados con BinaryFormatter hacia un nuevo servicio moderno en .NET Core 8, cumpliendo todos los requisitos de seguridad, compatibilidad y operación continua.

La solución incluye:

Proyecto MigracionService (principal, .NET 8)

Proyecto LegacyDeserializer (auxiliar, .NET Framework 4.8)

Proyecto MigracionService.Tests (tests unitarios)

Soporte para migración gradual, detección automática de formato, scheduler diario a las 11 PM

Uso de EF Core, JSON seguro, procesos externos, Strategy Pattern, Proxy Pattern, On-demand migration

🚀 Objetivo

Permitir:

✔ Leer datos serializados legacy (BinaryFormatter, no permitido en .NET 8)
✔ Escribir nuevos datos con formato moderno seguro (JSON)
✔ Detectar automáticamente formato legacy / moderno
✔ Migrar datos automáticamente cuando son accedidos
✔ Ejecutar un job nocturno (11 PM) para migración masiva
✔ Sin modificar el esquema base de la base de datos
✔ Sin habilitar BinaryFormatter en producción
✔ Manteniendo compatibilidad con datos históricos

🏗 Arquitectura General
                 ┌──────────────────────────────┐
                 │  MigracionService (.NET 8)   │
                 │------------------------------│
                 │ EF Core                      │
                 │ Repositorio                  │
                 │ Serialization Strategy       │
                 │ MigracionScheduler (11 PM)   │
                 │ Migracion Gradual            │
                 └─────────────┬────────────────┘
                               │ llama a proceso externo
                               ▼
              ┌─────────────────────────────────────────┐
              │ LegacyDeserializer (.NET Framework 4.8) │
              │-----------------------------------------│
              │ Deserializa BinaryFormatter             │
              │ Salida JSON segura                      │
              └─────────────────────────────────────────┘

🧠 Reto principal

El desafío central es que BinaryFormatter está prohibido en .NET Core 8 por razones de seguridad.

❌ No puede habilitarse
❌ No puede usarse con reflection
❌ No puede ejecutarse en producción

Pero la base de datos contiene años de datos serializados con BinaryFormatter.

La solución debe:

Leerlos sin romper compatibilidad

Permitir operar mientras se migran

Evitar riesgos de seguridad

No detener el servicio nocturno

💡 Solución Técnica
✔ 1. Proyecto principal en .NET 8 — MigracionService

Implementa:

EF Core con SQL Server

SerializationStrategyFactory

LegacyBinaryFormatterProxy

ConfiguracionMigrator

MigracionScheduler (tarea nocturna 11 PM)

Nuevos registros se serializan como JSON seguro:

{
  "Id": 5,
  "Parametro": "ValorX",
  "Opciones": { "Modo": "Avanzado" },
  "Dependencias": [ "A", "B", "C" ],
  "UltimaActualizacion": "2025-01-01"
}

✔ 2. Proyecto auxiliar .NET Framework — LegacyDeserializer

Este ejecutable externo:

Deserializa BinaryFormatter (legal solo en .NET 4.8)

Convierte resultado a JSON

Lo devuelve a MigracionService vía STDOUT

✔ 3. Migración bajo demanda + bulk nocturna

Cada vez que un ID se lee:

Detecta si es BinaryFormatter

Llama al proceso externo

Recibe JSON

Guarda nueva versión en JSON en la misma tabla

Marca VersionMigracion = 1

De noche a las 11 PM:

Se ejecuta BackgroundService

Migra todos los registros pendientes

⚙ Configuración
appsettings.json
{
  "ConnectionStrings": {
    "Default": "Server=localhost;Database=PruebaTecnicaMigracion;Trusted_Connection=True;TrustServerCertificate=True"
  },

  "LegacyDeserializer": {
    "Path": "LegacyDeserializer.exe"
  },

  "Scheduler": {
    "Enabled": true,
    "Hour": 23,
    "Minute": 0
  }
}

▶ Ejecución
Migración manual
dotnet run


Ejemplo:

Ingrese ID:
1
Migrado correctamente en formato JSON.

Migración automática (cada noche 11 PM)

La aplicación corre como servicio y ejecuta:

MigracionScheduler → MigracionService → ConfiguracionMigrator

🧪 Pruebas unitarias (.NET 8)

Incluye pruebas para:

Lectura de BinaryFormatter usando dummy proxy

Lectura de JSON moderno

Migración automática

Detección automática de formato

Repositorio con EF InMemory

Se ejecutan con:

dotnet test

🧩 Detección de formato

BinaryFormatter comienza con:

0x00000100 0000FFFF 0100FFFF …


JSON moderno comienza con:

{


Registros sin datos:

NULL


Esto permite elegir la estrategia correcta mediante Strategy Pattern.

🔐 Seguridad

BinaryFormatter NUNCA se ejecuta en .NET 8

Se aísla en un proceso externo

El .exe auxilia solo acepta bytes de entrada y produce JSON

Ningún dato inseguro entra al nuevo sistema

📦 Despliegue en producción
Archivos necesarios
/MigracionService.exe
/LegacyDeserializer.exe
/appsettings.json


No requiere IIS, solo SQL Server.

Permisos

Permiso para ejecutar un proceso externo

Permiso para escribir archivos temporales

📄 Flujo de Migración
Usuario pide ID → 
   Detectar formato →
      Si JSON → devolver →
      Si BinaryFormatter →
           exportar VARBINARY a temp file →
           ejecutar LegacyDeserializer →
           recibir JSON →
           guardar JSON seguro →
           marcar migrado

🔚 Conclusión

El sistema garantiza:

Compatibilidad total con datos antiguos

Seguridad moderna

Migración progresiva sin downtime

Código limpio, testeable, desacoplado y profesional

Facilidad de despliegue

Cumplimiento estricto del enunciado de la prueba

❓ Preguntas del comité (y respuestas)

1. ¿Por qué no habilitaste BinaryFormatter en .NET 8?
Porque está deshabilitado por seguridad y no permitido en producción.

2. ¿Por qué un proceso externo?
Porque es la única forma segura y permitida de mantener compatibilidad con BinaryFormatter.

3. ¿Por qué JSON y no MessagePack?
JSON es más transparente para debugging y cumple el requisito de formato seguro moderno.

4. ¿Qué pasa si falla la migración?
Se conserva el VARBINARY original y se registra el error; nunca se pierde información histórica.

5. ¿Se puede extender a una migración automática al 100 %?
Sí. Basta con ejecutar el scheduler sin límite.