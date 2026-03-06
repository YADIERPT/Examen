using System;
using System.Collections.Generic;

namespace Application.DTOs;

public record RestauranteDto(int Id, string Nombre, string? Especialidad, string HorarioApertura, string HorarioCierre);

public record PlatilloDto(int Id, int IdRestaurante, string Nombre, decimal Precio, bool Disponible);

public record PedidoDto(int Id, int IdUsuario, DateTimeOffset FechaHora, decimal CostoEnvio, List<DetallePedidoDto> Detalles, decimal Total);

public record DetallePedidoDto(int Id, int IdPlatillo, string PlatilloNombre, int Cantidad, decimal Subtotal);
