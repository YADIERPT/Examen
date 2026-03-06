USE UTILITY;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Restaurante')
BEGIN
    CREATE TABLE Restaurante (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Especialidad NVARCHAR(100) NULL,
        HorarioApertura TIME NOT NULL,
        HorarioCierre TIME NOT NULL,
        CONSTRAINT CHK_Restaurante_Nombre CHECK (Nombre <> '')
    );
END
ELSE
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Restaurante') AND name = 'Nombre')
        ALTER TABLE Restaurante ADD Nombre NVARCHAR(100) NOT NULL DEFAULT '';
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Restaurante') AND name = 'Especialidad')
        ALTER TABLE Restaurante ADD Especialidad NVARCHAR(100) NULL;
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Restaurante') AND name = 'HorarioApertura')
        ALTER TABLE Restaurante ADD HorarioApertura TIME NOT NULL DEFAULT '08:00:00';
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Restaurante') AND name = 'HorarioCierre')
        ALTER TABLE Restaurante ADD HorarioCierre TIME NOT NULL DEFAULT '20:00:00';
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Platillo')
BEGIN
    CREATE TABLE Platillo (
        IdPlatillo INT IDENTITY(1,1) PRIMARY KEY,
        IdRestaurante INT NOT NULL,
        Nombre NVARCHAR(100) NOT NULL,
        Precio DECIMAL(18,2) NOT NULL,
        Disponible BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_Platillo_Restaurante FOREIGN KEY (IdRestaurante) REFERENCES Restaurante(Id) ON DELETE CASCADE,
        CONSTRAINT CHK_Platillo_Precio CHECK (Precio > 0),
        CONSTRAINT CHK_Platillo_Nombre CHECK (Nombre <> '')
    );
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Pedido')
BEGIN
    CREATE TABLE Pedido (
        IdPedido INT IDENTITY(1,1) PRIMARY KEY,
        IdUsuario INT NOT NULL,
        FechaHora DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        CostoEnvio DECIMAL(18,2) NOT NULL DEFAULT 0,
        CONSTRAINT CHK_Pedido_CostoEnvio CHECK (CostoEnvio >= 0)
    );
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DetallePedido')
BEGIN
    CREATE TABLE DetallePedido (
        IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
        IdPedido INT NOT NULL,
        IdPlatillo INT NOT NULL,
        Cantidad INT NOT NULL,
        Subtotal DECIMAL(18,2) NOT NULL,
        CONSTRAINT FK_Detalle_Pedido FOREIGN KEY (IdPedido) REFERENCES Pedido(IdPedido) ON DELETE CASCADE,
        CONSTRAINT FK_Detalle_Platillo FOREIGN KEY (IdPlatillo) REFERENCES Platillo(IdPlatillo),
        CONSTRAINT CHK_Detalle_Cantidad CHECK (Cantidad > 0),
        CONSTRAINT CHK_Detalle_Subtotal CHECK (Subtotal >= 0)
    );
END
