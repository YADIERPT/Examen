<context>
La capa Infrastructure del sistema FoodCampus accede a SQL Server. Aquí se requieren modelos de persistencia (POCOs) que representen EXACTAMENTE las columnas de la base de datos para usarlos con Dapper.

Clean Architecture (recordatorio):
- Domain: entidades puras, sin dependencias externas.
- Application: casos de uso, DTOs e interfaces (solo referencia a Domain).
- Infrastructure: persistencia (Dapper/SQL) e implementaciones (referencia a Application).
- API (Consola): menú + DI; no debe contener acceso a DB.
</context>

<role>
Actúa como un desarrollador backend experto en Dapper y modelado de datos para SQL Server.
</role>

<instructions>
Genera los modelos de base de datos (POCOs) para Infrastructure que representen las tablas:
- Restaurante
- Platillo
- Pedido
- DetallePedido

Reglas:
- Deben reflejar EXACTAMENTE las columnas y tipos del esquema SQL Server.
- Usa tipos C# adecuados:
  - TIME -> `TimeSpan` (o explica/elige alternativa consistente para Dapper).
  - DECIMAL -> `decimal`.
  - BIT -> `bool`.
  - DATETIME2 -> `DateTime`.
- Sin lógica de negocio, sin validaciones, sin métodos de dominio.
- Nombres de propiedades coherentes con columnas (puedes usar convenciones estándar de Dapper).
</instructions>

<constraints>
POCO classes.
Sin lógica de negocio.
</constraints>

<output_format>
Devuelve las clases C# completas listas para el proyecto `Infrastructure`.
</output_format>
