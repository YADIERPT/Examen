<context>
Estamos desarrollando la capa de presentación `API` como una aplicación de consola en .NET 10 usando C# 14 para FoodCampus.

Clean Architecture (estricto):
- Raíz del repo: EXACTAMENTE /db-scripts, /prompts, /src.
- /src contiene 4 proyectos: Domain, Application, Infrastructure, API (Consola).
- La consola NO debe contener acceso a DB (ni SQL, ni Dapper, ni conexiones).
- (Restricción del examen) La consola no debe “depender” de Infrastructure en su código de flujo; solo interactúa con Application (casos de uso).
</context>

<role>
Actúa como un desarrollador experto en aplicaciones de consola con Clean Architecture, DI y C# 14.
</role>

<instructions>
Genera `Program.cs` con un menú interactivo:
1) Registrar restaurante
2) Ver restaurantes
3) Registrar pedido (maestro + detalles)
4) Consultar pedidos por usuario
5) Agregar platillo a restaurante
6) Salir

Requisitos de robustez (obligatorios):
- La app NO debe cerrarse por errores de formato (ej. letras en lugar de números).
  - Usa `TryParse` y bucles de reintento.
- Captura fallas de conexión/timeout hacia Somee (excepciones de SQL) e imprime mensajes amigables.
- Los mensajes de error deben imprimirse en rojo (ConsoleColor.Red) y luego restaurar el color.

DI / arquitectura:
- Usa `Microsoft.Extensions.DependencyInjection` (`ServiceCollection`) y registra casos de uso e interfaces.
- REQUISITO C# 14: demuestra "unbound generics" + `nameof(IRepository<>)` en la configuración de DI o logging.
  - Ejemplo aceptable: registrar un genérico abierto con `typeof(IRepository<>)` y también registrar/loguear el nombre con `nameof(IRepository<>)`.

Restricción de dependencias:
- El flujo del menú solo puede llamar a casos de uso de Application (no repositorios, no Dapper).
- Si necesitas “cargar” Infrastructure para registro de DI sin acoplar la consola, propone un enfoque de composición (por ejemplo: un `IServiceInstaller` definido en Application, implementado en Infrastructure y descubierto vía reflexión).

UX mínimo:
- Imprime un “recibo” del pedido con total (suma de subtotales + costo envío).
- Mantén el menú en loop hasta salir.
</instructions>

<constraints>
No acceder directamente a DB desde la consola.
Solo usar casos de uso (Application).
</constraints>

<output_format>
Devuelve únicamente el contenido de:

/src/API/Program.cs
</output_format>
