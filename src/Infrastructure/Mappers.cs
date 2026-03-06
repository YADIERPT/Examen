using System;
using System.Linq;
using Domain;
using Infrastructure.DataModels;

namespace Infrastructure.Mappers;

public static class FoodCampusMapper
{
    public static Restaurante ToDomain(this RestauranteDb db) => new()
    {
        Id = db.Id,
        Nombre = db.Nombre,
        Especialidad = db.Especialidad,
        HorarioApertura = TimeOnly.FromTimeSpan(db.HorarioApertura),
        HorarioCierre = TimeOnly.FromTimeSpan(db.HorarioCierre)
    };

    public static RestauranteDb ToDb(this Restaurante domain) => new()
    {
        Id = domain.Id,
        Nombre = domain.Nombre,
        Especialidad = domain.Especialidad,
        HorarioApertura = domain.HorarioApertura.ToTimeSpan(),
        HorarioCierre = domain.HorarioCierre.ToTimeSpan()
    };

    public static Platillo ToDomain(this PlatilloDb db) => new()
    {
        IdPlatillo = db.IdPlatillo,
        IdRestaurante = db.IdRestaurante,
        Nombre = db.Nombre,
        Precio = db.Precio,
        Disponible = db.Disponible
    };

    public static PlatilloDb ToDb(this Platillo domain) => new()
    {
        IdPlatillo = domain.IdPlatillo,
        IdRestaurante = domain.IdRestaurante,
        Nombre = domain.Nombre,
        Precio = domain.Precio,
        Disponible = domain.Disponible
    };

    public static Pedido ToDomain(this PedidoDb db) => new()
    {
        IdPedido = db.IdPedido,
        IdUsuario = db.IdUsuario,
        FechaHora = new DateTimeOffset(db.FechaHora),
        CostoEnvio = db.CostoEnvio
    };

    public static PedidoDb ToDb(this Pedido domain) => new()
    {
        IdPedido = domain.IdPedido,
        IdUsuario = domain.IdUsuario,
        FechaHora = domain.FechaHora.DateTime,
        CostoEnvio = domain.CostoEnvio
    };

    public static DetallePedido ToDomain(this DetallePedidoDb db) => new()
    {
        IdDetalle = db.IdDetalle,
        IdPedido = db.IdPedido,
        IdPlatillo = db.IdPlatillo,
        Cantidad = db.Cantidad,
        Subtotal = db.Subtotal
    };

    public static DetallePedidoDb ToDb(this DetallePedido domain) => new()
    {
        IdDetalle = domain.IdDetalle,
        IdPedido = domain.IdPedido,
        IdPlatillo = domain.IdPlatillo,
        Cantidad = domain.Cantidad,
        Subtotal = domain.Subtotal
    };
}
