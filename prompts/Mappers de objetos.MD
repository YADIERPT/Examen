<context>
El sistema FoodCampus sigue Clean Architecture. Se requiere convertir entre:
- Entidades de dominio (Domain)
- Modelos de persistencia/DB (Infrastructure, usados con Dapper)

Los mappers NO deben introducir dependencias externas ni lógica de infraestructura en Domain.
</context>

<role>
Actúa como un ingeniero experto en mapeo de datos.
</role>

<instructions>
Crea mappers para convertir:
- Domain -> Database
- Database -> Domain

Entidades a mapear:
- Restaurante
- Platillo
- Pedido
- DetallePedido

Requisitos:
- Implementa mappers como clases estáticas.
- Evita librerías externas (AutoMapper, etc.).
- Incluye mapeo de colecciones: `Pedido` <-> detalles (si aplica en el modelo que propongas).
- Mantén el dominio consistente: no “rompas” invariantes (si una propiedad del dominio valida, el mapper debe crear objetos válidos).
</instructions>

<constraints>
Sin librerías externas.
Código claro y directo.
</constraints>

<output_format>
Devuelve el código C# de los mappers (organizado por archivo/namespace sugerido).
</output_format>
