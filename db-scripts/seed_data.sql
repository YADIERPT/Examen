USE UTILITY;
GO

IF NOT EXISTS (SELECT TOP 1 1 FROM Restaurante)
BEGIN
    INSERT INTO Restaurante (Nombre, Especialidad, HorarioApertura, HorarioCierre) VALUES
    ('Comedor Central', 'Menu Ejecutivo', '08:00', '18:00'),
    ('La Carreta', 'Tacos y Tortas', '10:00', '22:00'),
    ('Pizzeria Campus', 'Pizzas Artesanales', '11:00', '23:00'),
    ('Sushi Roll', 'Comida Japonesa', '12:00', '21:00'),
    ('El Rincon del Cafe', 'Postres y Cafe', '07:00', '20:00');

    INSERT INTO Platillo (IdRestaurante, Nombre, Precio, Disponible) VALUES
    (1, 'Arroz con Pollo', 55.00, 1),
    (1, 'Lentejas con Chorizo', 45.00, 1),
    (1, 'Milanesa de Res', 60.00, 1),
    (2, 'Taco al Pastor', 15.00, 1),
    (2, 'Torta Cubana', 50.00, 1),
    (2, 'Gringa Especial', 45.00, 1),
    (3, 'Pizza Pepperoni Mediana', 120.00, 1),
    (3, 'Pizza Hawaiana Mediana', 125.00, 1),
    (3, 'Pizza Vegetariana', 110.00, 1),
    (4, 'California Roll', 80.00, 1),
    (4, 'Sashimi de Salmon', 110.00, 1),
    (4, 'Ramen Tonkotsu', 95.00, 1),
    (5, 'Espresso Doble', 35.00, 1),
    (5, 'Rebanada de Pastel', 45.00, 1),
    (5, 'Muffin de Arandano', 30.00, 1);

    INSERT INTO Pedido (IdUsuario, FechaHora, CostoEnvio) VALUES
    (101, SYSDATETIME(), 15.00),
    (102, SYSDATETIME(), 10.00),
    (103, SYSDATETIME(), 0.00);

    INSERT INTO DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal) VALUES
    (1, 1, 1, 55.00),
    (1, 2, 1, 45.00),
    (2, 4, 3, 45.00),
    (2, 5, 1, 50.00),
    (3, 7, 1, 120.00);
END
