IF DB_ID(N'PedidosDB') IS NULL
    CREATE DATABASE PedidosDB;
GO
USE PedidosDB;
GO
IF OBJECT_ID(N'dbo.Pedidos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Pedidos (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Cliente NVARCHAR(100) NOT NULL,
        Importe DECIMAL(10,2) NOT NULL,
        Cantidad INT NOT NULL
    );
    INSERT INTO dbo.Pedidos (Cliente, Importe, Cantidad) VALUES (N'Ana',29.99,15), (N'Luis',189.99,8), (N'Marta',19.95,25), (N'Pablo',49.90,12);
END;
GO
