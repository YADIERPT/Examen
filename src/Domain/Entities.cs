using System;
using System.Collections.Generic;

namespace Domain;

public class Restaurante
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Especialidad { get; set; }
    public TimeOnly HorarioApertura { get; set; }
    public TimeOnly HorarioCierre { get; set; }
}

public class Platillo
{
    public int IdPlatillo { get; set; }
    public int IdRestaurante { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Disponible { get; set; } = true;

    public decimal Precio
    {
        get => field;
        set
        {
            if (value <= 0) throw new ArgumentException("El precio debe ser mayor a 0.");
            field = value;
        }
    }
}

public class Pedido
{
    public int IdPedido { get; set; }
    public int IdUsuario { get; set; }
    public DateTimeOffset FechaHora { get; set; } = DateTimeOffset.Now;
    public List<DetallePedido> Detalles { get; set; } = [];

    public decimal CostoEnvio
    {
        get => field;
        set
        {
            if (value < 0) throw new ArgumentException("El costo de envío no puede ser negativo.");
            field = value;
        }
    }
}

public class DetallePedido
{
    public int IdDetalle { get; set; }
    public int IdPedido { get; set; }
    public int IdPlatillo { get; set; }
    public decimal Subtotal { get; set; }

    public int Cantidad
    {
        get => field;
        set
        {
            if (value <= 0) throw new ArgumentException("La cantidad debe ser mayor a 0.");
            field = value;
        }
    }
}

public static class RestauranteExtensions
{
    public static bool IsOpenNow(this Restaurante restaurante)
    {
        var now = TimeOnly.FromDateTime(DateTime.Now);
        if (restaurante.HorarioApertura < restaurante.HorarioCierre)
        {
            return now >= restaurante.HorarioApertura && now <= restaurante.HorarioCierre;
        }
        else // Cruza medianoche
        {
            return now >= restaurante.HorarioApertura || now <= restaurante.HorarioCierre;
        }
    }
}
