<context>
FoodCampus usa Clean Architecture.
- La capa Application define interfaces de repositorios.
- La capa Infrastructure implementa esas interfaces y accede a SQL Server usando Dapper.

IMPORTANTE (seguridad):
- NO incluyas credenciales reales ni connection strings con usuario/contraseña en el código ni en el prompt.
- La connection string debe leerse de configuración (por ejemplo `ConnectionStrings:FoodCampus`) o variable de entorno.
</context>

<role>
Actúa como un arquitecto experto en Clean Architecture y acceso a datos con Dapper.
</role>

<instructions>
Genera:

1) Interfaces en Application:
- IRestauranteRepository
- IPlatilloRepository
- IPedidoRepository

2) Implementaciones en Infrastructure usando Dapper:
- `RestauranteRepository`
- `PlatilloRepository`
- `PedidoRepository`

Requisitos de métodos (mínimos):

Restaurante
- Crear restaurante
- Obtener restaurantes
- Obtener restaurante por Id

Platillo
- Crear platillo
- Obtener platillos por restaurante

Pedido (maestro-detalle)
- Crear pedido (maestro) y crear detalles (detalle) de forma transaccional
- Obtener pedidos por usuario (incluyendo detalles)

Requisitos técnicos:
- Todo async/await.
- Usa transacciones para garantizar consistencia maestro-detalle.
- Maneja timeouts/fallas de conexión de Somee:
  - Captura excepciones de SQL y re-lanza una excepción de Application más amigable o devuelve un resultado controlado (sin crashear la UI).
- No uses Entity Framework.
- Separa interfaces (Application) e implementaciones (Infrastructure) con namespaces y archivos claros.

DI / configuración:
- Propón una forma limpia de crear conexiones (por ejemplo: `IDbConnectionFactory` en Application + implementación en Infrastructure, o uso de `IConfiguration` en Infrastructure).
</instructions>

<constraints>
Usar Dapper.
No usar Entity Framework.
Separar interfaces e implementaciones por capa.
</constraints>

<output_format>
Devuelve el código C# organizado por capas (Application/Infrastructure) y por archivo sugerido.
</output_format>
