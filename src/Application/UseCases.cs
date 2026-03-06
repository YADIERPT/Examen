using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Domain;

namespace Application.UseCases;

public class GestionRestaurante(IRestauranteRepository repository)
{
    public async Task<int> RegistrarRestaurante(string nombre, string? especialidad, TimeOnly apertura, TimeOnly cierre)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre es obligatorio.");
        
        var restaurante = new Restaurante
        {
            Nombre = nombre,
            Especialidad = especialidad,
            HorarioApertura = apertura,
            HorarioCierre = cierre
        };
        
        return await repository.CreateAsync(restaurante);
    }

    public async Task<IEnumerable<RestauranteDto>> ConsultarRestaurantes()
    {
        var restaurantes = await repository.GetAllAsync();
        return restaurantes.Select(r => new RestauranteDto(r.Id, r.Nombre, r.Especialidad, r.HorarioApertura.ToString(), r.HorarioCierre.ToString()));
    }
}

public class GestionPlatillo(IPlatilloRepository repository)
{
    public async Task<int> RegistrarPlatillo(int restauranteId, string nombre, decimal precio)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre del platillo es obligatorio.");
        if (precio <= 0) throw new ArgumentException("El precio debe ser mayor a 0.");

        var platillo = new Platillo
        {
            IdRestaurante = restauranteId,
            Nombre = nombre,
            Precio = precio,
            Disponible = true
        };

        return await repository.CreateAsync(platillo);
    }

    public async Task<IEnumerable<PlatilloDto>> ConsultarPlatillosPorRestaurante(int restauranteId)
    {
        var platillos = await repository.GetByRestauranteIdAsync(restauranteId);
        return platillos.Select(p => new PlatilloDto(p.IdPlatillo, p.IdRestaurante, p.Nombre, p.Precio, p.Disponible));
    }
}

public class GestionPedido(IPedidoRepository pedidoRepository, IPlatilloRepository platilloRepository)
{
    public async Task<int> RegistrarPedido(int usuarioId, decimal costoEnvio, List<(int platilloId, int cantidad)> items)
    {
        if (usuarioId <= 0) throw new ArgumentException("ID de usuario no válido.");
        if (costoEnvio < 0) throw new ArgumentException("El costo de envío no puede ser negativo.");
        if (items == null || items.Count == 0) throw new ArgumentException("El pedido debe tener al menos un platillo.");

        var pedido = new Pedido
        {
            IdUsuario = usuarioId,
            CostoEnvio = costoEnvio,
            FechaHora = DateTimeOffset.Now,
            Detalles = new List<DetallePedido>()
        };

        foreach (var item in items)
        {
            var platillo = await platilloRepository.GetByIdAsync(item.platilloId);
            if (platillo == null) throw new ArgumentException($"El platillo {item.platilloId} no existe.");
            if (!platillo.Disponible) throw new ArgumentException($"El platillo {platillo.Nombre} no está disponible.");

            pedido.Detalles.Add(new DetallePedido
            {
                IdPlatillo = item.platilloId,
                Cantidad = item.cantidad,
                Subtotal = platillo.Precio * item.cantidad
            });
        }

        return await pedidoRepository.CreateWithDetailsAsync(pedido);
    }

    public async Task<IEnumerable<PedidoDto>> ConsultarPedidosPorUsuario(int usuarioId)
    {
        var pedidos = await pedidoRepository.GetByUserIdAsync(usuarioId);
        
        // Asumiendo que IPedidoRepository.GetByUserIdAsync ya incluye detalles o que los mappers se encargarán
        // Para este ejercicio simplificado, transformaremos a DTO
        return pedidos.Select(p => new PedidoDto(
            p.IdPedido,
            p.IdUsuario,
            p.FechaHora,
            p.CostoEnvio,
            p.Detalles.Select(d => new DetallePedidoDto(d.IdDetalle, d.IdPlatillo, "Platillo", d.Cantidad, d.Subtotal)).ToList(),
            p.Detalles.Sum(d => d.Subtotal) + p.CostoEnvio
        ));
    }
}
