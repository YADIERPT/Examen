<variables_globales>
database_name: UTILITY
</variables_globales>

<context>
Existe una base de datos SQL Server para el sistema FoodCampus (Somee.com plan gratuito: 30 MB datos + 30 MB logs).
Necesitamos insertar datos dummy para desarrollo sin rebasar la cuota.
</context>

<role>
Actúa como un ingeniero de bases de datos que genera datos dummy realistas para desarrollo en SQL Server.
</role>

<instructions>
Genera un script SQL (solo INSERT/UPDATE) para poblar con datos de prueba las tablas:
- Restaurante
- Platillo
- Pedido
- DetallePedido

Restricción de infraestructura (Somee):
- Insertar máximo 15 restaurantes.
- Cada restaurante debe tener entre 3 y 5 platillos.
- Insertar solo "unos pocos" pedidos históricos (ej. 6 a 12 pedidos).
- Cada pedido debe tener entre 1 y 3 detalles.
- Mantén el volumen bajo (no loops que inserten cientos/miles).

Reglas de integridad (deben cumplirse):
- Respeta claves foráneas.
- Precio > 0, Cantidad > 0, CostoEnvio >= 0.
- Calcula Subtotal coherente (Cantidad * Precio) y/o coherente con el platillo elegido.

Re-ejecutable (deseable):
- Evita duplicar datos si el script se corre más de una vez (por ejemplo, usa `IF NOT EXISTS` por nombre o valida si las tablas ya tienen filas).

Orden de inserción sugerido:
1) Restaurante
2) Platillo
3) Pedido
4) DetallePedido
</instructions>

<constraints>
Compatible con SQL Server.
Volumen bajo por cuota de Somee.
</constraints>

<output_format>
Devuelve únicamente el script SQL de INSERT listo para ejecutar.
Guárdalo como:

/db-scripts/seed_data.sql
</output_format>
