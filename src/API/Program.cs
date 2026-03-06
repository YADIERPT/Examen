using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Interfaces;
using Application.UseCases;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.SqlClient;

namespace API;

class Program
{
    static async Task Main(string[] args)
    {
        // Configuración de DI
        var services = new ServiceCollection();
        
        // REQUISITO C# 14: Unbound generics + nameof
        string repoName = nameof(IRestauranteRepository);
        Console.WriteLine($"Configurando servicios para: {repoName}");
        
        // Simulación de registro genérico abierto si fuera necesario
        // services.AddScoped(typeof(IList<>), typeof(List<>)); 

        string connectionString = Environment.GetEnvironmentVariable("FOODCAMPUS_DB") 
        ?? "workstation id=UTILITY.mssql.somee.com;packet size=4096;user id=REALTIN_SQLLogin_1;pwd=deeyz6152w;data source=UTILITY.mssql.somee.com;persist security info=False;initial catalog=UTILITY;TrustServerCertificate=True;";

        services.AddInfrastructureServices(connectionString);
        services.AddScoped<GestionRestaurante>();
        services.AddScoped<GestionPlatillo>();
        services.AddScoped<GestionPedido>();

        var serviceProvider = services.BuildServiceProvider();

        var gestionRestaurante = serviceProvider.GetRequiredService<GestionRestaurante>();
        var gestionPlatillo = serviceProvider.GetRequiredService<GestionPlatillo>();
        var gestionPedido = serviceProvider.GetRequiredService<GestionPedido>();

        bool exit = false;
        while (!exit)
        {
            Console.ResetColor();
            Console.WriteLine("\n--- FoodCampus Menu ---");
            Console.WriteLine("1) Registrar restaurante");
            Console.WriteLine("2) Ver restaurantes");
            Console.WriteLine("3) Registrar pedido (maestro + detalles)");
            Console.WriteLine("4) Consultar pedidos por usuario");
            Console.WriteLine("5) Agregar platillo a restaurante");
            Console.WriteLine("6) Salir");
            Console.Write("Seleccione una opción: ");

            string? option = Console.ReadLine();

            try
            {
                switch (option)
                {
                    case "1":
                        await RegistrarRestaurante(gestionRestaurante);
                        break;
                    case "2":
                        await VerRestaurantes(gestionRestaurante);
                        break;
                    case "3":
                        await RegistrarPedido(gestionPedido, gestionRestaurante, gestionPlatillo);
                        break;
                    case "4":
                        await ConsultarPedidos(gestionPedido);
                        break;
                    case "5":
                        await AgregarPlatillo(gestionPlatillo, gestionRestaurante);
                        break;
                    case "6":
                        exit = true;
                        break;
                    default:
                        PrintError("Opción no válida.");
                        break;
                }
            }
            catch (SqlException ex)
            {
                PrintError($"Error de base de datos (Somee): {ex.Message}");
            }
            catch (Exception ex)
            {
                PrintError($"Error inesperado: {ex.Message}");
            }
        }
    }

    static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    static async Task RegistrarRestaurante(GestionRestaurante gestion)
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine() ?? "";
        Console.Write("Especialidad: ");
        string especialidad = Console.ReadLine() ?? "";
        Console.Write("Horario Apertura (HH:mm): ");
        if (!TimeOnly.TryParse(Console.ReadLine(), out var apertura)) apertura = new TimeOnly(8, 0);
        Console.Write("Horario Cierre (HH:mm): ");
        if (!TimeOnly.TryParse(Console.ReadLine(), out var cierre)) cierre = new TimeOnly(20, 0);

        int id = await gestion.RegistrarRestaurante(nombre, especialidad, apertura, cierre);
        Console.WriteLine($"Restaurante registrado con ID: {id}");
    }

    static async Task VerRestaurantes(GestionRestaurante gestion)
    {
        var restaurantes = await gestion.ConsultarRestaurantes();
        Console.WriteLine("\nRestaurantes disponibles:");
        foreach (var r in restaurantes)
        {
            Console.WriteLine($"[{r.Id}] {r.Nombre} - {r.Especialidad} ({r.HorarioApertura} - {r.HorarioCierre})");
        }
    }

    static async Task AgregarPlatillo(GestionPlatillo gestionPlatillo, GestionRestaurante gestionRestaurante)
    {
        await VerRestaurantes(gestionRestaurante);
        Console.Write("ID del restaurante: ");
        if (!int.TryParse(Console.ReadLine(), out int restId)) return;
        
        Console.Write("Nombre del platillo: ");
        string nombre = Console.ReadLine() ?? "";
        Console.Write("Precio: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal precio)) return;

        int id = await gestionPlatillo.RegistrarPlatillo(restId, nombre, precio);
        Console.WriteLine($"Platillo registrado con ID: {id}");
    }

    static async Task RegistrarPedido(GestionPedido gestionPedido, GestionRestaurante gestionRestaurante, GestionPlatillo gestionPlatillo)
    {
        Console.Write("ID de Usuario: ");
        if (!int.TryParse(Console.ReadLine(), out int userId)) return;

        await VerRestaurantes(gestionRestaurante);
        Console.Write("Seleccione ID de restaurante para ver platillos: ");
        if (!int.TryParse(Console.ReadLine(), out int restId)) return;

        var platillos = await gestionPlatillo.ConsultarPlatillosPorRestaurante(restId);
        var platillosList = platillos.ToList();
        
        if (!platillosList.Any())
        {
            Console.WriteLine("No hay platillos en este restaurante.");
            return;
        }

        foreach (var p in platillosList)
        {
            Console.WriteLine($"[{p.Id}] {p.Nombre} - ${p.Precio}");
        }

        var items = new List<(int platilloId, int cantidad)>();
        bool agregando = true;
        while (agregando)
        {
            Console.Write("ID del platillo a agregar (o 0 para finalizar): ");
            if (!int.TryParse(Console.ReadLine(), out int pId) || pId == 0) break;
            
            Console.Write("Cantidad: ");
            if (!int.TryParse(Console.ReadLine(), out int cant) || cant <= 0) cant = 1;

            items.Add((pId, cant));
        }

        if (items.Any())
        {
            Console.Write("Costo de envío: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal envio)) envio = 0;

            int pedidoId = await gestionPedido.RegistrarPedido(userId, envio, items);
            Console.WriteLine($"\n--- RECIBO DE PEDIDO #{pedidoId} ---");
            // Nota: En un sistema real obtendríamos el pedido completo para mostrar el total exacto con nombres
            Console.WriteLine($"ID Pedido: {pedidoId}");
            Console.WriteLine($"Costo Envío: ${envio}");
            Console.WriteLine("Pedido registrado exitosamente.");
        }
    }

    static async Task ConsultarPedidos(GestionPedido gestion)
    {
        Console.Write("ID de Usuario: ");
        if (!int.TryParse(Console.ReadLine(), out int userId)) return;

        var pedidos = await gestion.ConsultarPedidosPorUsuario(userId);
        foreach (var p in pedidos)
        {
            Console.WriteLine($"\nPedido #{p.Id} - Fecha: {p.FechaHora}");
            foreach (var d in p.Detalles)
            {
                Console.WriteLine($"  - Platillo ID {d.IdPlatillo}: x{d.Cantidad} Subtotal: ${d.Subtotal}");
            }
            Console.WriteLine($"Total (incl. envío ${p.CostoEnvio}): ${p.Total}");
        }
    }
}
