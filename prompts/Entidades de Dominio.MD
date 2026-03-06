<context>
Estamos desarrollando el proyecto `Domain` del sistema FoodCampus en .NET 10 usando C# 14 bajo principios de Clean Architecture.
Estructura del repo (raíz): EXACTAMENTE /db-scripts, /prompts, /src.
Estructura de solución dentro de /src: 4 proyectos no negociables: Domain, Application, Infrastructure, API (Consola).
</context>

<role>
Actúa como un arquitecto de software experto en diseño de dominio (DDD ligero) y C# moderno.
</role>

<instructions>
Genera las entidades de dominio (clases C#) para:
- Restaurante
- Platillo
- Pedido
- DetallePedido

Reglas de negocio (obligatorias) usando C# 14:
- Cantidad: estrictamente mayor a 0.
- Precio: estrictamente mayor a 0.
- CostoEnvio: no negativo.

REQUISITO C# 14 (obligatorio):
- Usa la palabra clave `field` dentro del `set` de las propiedades para validar reglas SIN usar campos de respaldo privados explícitos.
  Ejemplos esperados: `Cantidad`, `Precio`, `CostoEnvio` validan en su `set` y asignan a `field`.

REQUISITO C# 14 (obligatorio):
- Implementa "extension members" para cálculos derivados. Ejemplo mínimo: una propiedad de extensión para `Restaurante` que indique si está abierto actualmente usando `HorarioApertura` y `HorarioCierre` (considera el caso de horario que cruza medianoche).

Modelado mínimo:
- `Pedido` debe contener `List<DetallePedido> Detalles` inicializada (no null).
- Usa tipos adecuados: `TimeOnly` para horarios en el dominio, `DateTime`/`DateTimeOffset` para fecha/hora del pedido (elige uno y sé consistente).
- Mantén el dominio puro: sin atributos de EF, sin Dapper, sin referencias a Infrastructure/UI.
</instructions>

<constraints>
Cero dependencias externas en Domain.
No usar Entity Framework ni Dapper en Domain.
</constraints>

<output_format>
Devuelve las clases completas en C# listas para el proyecto `Domain`.
</output_format>
