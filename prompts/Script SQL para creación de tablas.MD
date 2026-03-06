<variables_globales>
database_name: UTILITY
</variables_globales>

<context>
Estás generando el script SQL inicial (DDL) para el sistema "FoodCampus" (Delivery universitario).

Tecnologías: SQL Server (Somee.com plan gratuito: 30 MB datos + 30 MB logs), app de consola .NET 10 con C# 14, Clean Architecture.
Estructura del repositorio (raíz): EXACTAMENTE /db-scripts, /prompts, /src.
</context>

<role>
Actúa como un arquitecto de bases de datos experto en SQL Server y diseño relacional.
</role>

<instructions>
Genera un script SQL (solo DDL) para crear y asegurar el esquema de FoodCampus en la base de datos indicada por `database_name`.

Requisitos de idempotencia (re-ejecutable):
- Para cada tabla usa `IF NOT EXISTS` para crearla si no existe.
- Si la tabla ya existe, verifica que existan TODAS las columnas esperadas. Si falta alguna, agréguela con `ALTER TABLE ... ADD`.
- Si faltan constraints (PK/FK/CHECK/DEFAULT), agrégalas de forma segura (verifica existencia por nombre en sys.*).

Tablas y columnas:

Restaurante
- Id (PK, identity)
- Nombre (obligatorio, no vacío, NVARCHAR con longitud razonable)
- Especialidad (nullable)
- HorarioApertura (TIME)
- HorarioCierre (TIME)

Platillo
- IdPlatillo (PK, identity)
- IdRestaurante (FK -> Restaurante.Id)
- Nombre (obligatorio, no vacío)
- Precio (DECIMAL, > 0)
- Disponible (BIT, default 1)

Pedido
- IdPedido (PK, identity)
- IdUsuario (obligatorio, entero)
- FechaHora (DATETIME2, default SYSDATETIME())
- CostoEnvio (DECIMAL, >= 0, default 0)

DetallePedido
- IdDetalle (PK, identity)
- IdPedido (FK -> Pedido.IdPedido)
- IdPlatillo (FK -> Platillo.IdPlatillo)
- Cantidad (INT, > 0)
- Subtotal (DECIMAL, >= 0)

Integridad obligatoria:
- PKs, FKs con `ON DELETE` definido conscientemente (elige una opción segura para este dominio y mantenla consistente).
- CHECK constraints: Cantidad > 0, Precio > 0, CostoEnvio >= 0, Nombre no vacío.
- Defaults donde aplique (Disponible, FechaHora, CostoEnvio).
- Índices mínimos (solo si aportan al rendimiento sin crecer demasiado el tamaño).

Notas Somee / cuota:
- Mantén el diseño ligero (sin columnas gigantes, sin índices excesivos).
</instructions>

<constraints>
Compatible con SQL Server.
Optimizado para base de datos pequeña (Somee).
Solo DDL (no INSERTs).
</constraints>

<output_format>
Devuelve únicamente el script SQL completo listo para ejecutarse.
Guárdalo como:

/db-scripts/create_tables.sql
</output_format>
