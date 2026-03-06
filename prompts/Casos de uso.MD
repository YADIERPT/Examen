<context>
La capa `Application` contiene los casos de uso del sistema FoodCampus y SOLO puede referenciar `Domain`.
No debe contener acceso a base de datos, ni Dapper, ni SQL, ni lógica de UI.
</context>

<role>
Actúa como un arquitecto experto en Clean Architecture (Application layer).
</role>

<instructions>
Implementa los casos de uso (clases C#) usando repositorios vía interfaces (definidas en Application):

GestiónRestaurante
- RegistrarRestaurante
- ConsultarRestaurantes

GestiónPlatillo
- RegistrarPlatillo
- ConsultarPlatillosPorRestaurante

GestiónPedido
- RegistrarPedido (maestro-detalle)
- ConsultarPedidosPorUsuario

Requisitos:
- Todo async/await.
- Valida reglas básicas (ej. no permitir cantidades <= 0) antes de llamar a repositorios, y/o apóyate en el dominio para invariantes.
- Usa DTOs si lo consideras necesario para no exponer entidades directamente a la UI (recomendado).
- No incluyas `Console`, no incluyas `SqlConnection`, no incluyas Dapper.
</instructions>

<constraints>
No acceder a base de datos.
No lógica de UI.
Referencia solo a Domain.
</constraints>

<output_format>
Devuelve clases C# para cada caso de uso (con interfaces/DTOs necesarios dentro de Application).
</output_format>
