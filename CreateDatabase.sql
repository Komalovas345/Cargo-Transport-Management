USE master;
GO

IF DB_ID(N'CargoTransport') IS NULL
    EXEC(N'CREATE DATABASE CargoTransport');
GO

USE CargoTransport;
GO

IF DB_NAME() <> N'CargoTransport'
    THROW 50002, N'Не удалось переключиться на CargoTransport.', 1;

-- Не изменяем уже созданные таблицы при повторном запуске.
IF OBJECT_ID(N'dbo.Clients', N'U') IS NOT NULL
   OR OBJECT_ID(N'dbo.Drivers', N'U') IS NOT NULL
   OR OBJECT_ID(N'dbo.Vehicles', N'U') IS NOT NULL
   OR OBJECT_ID(N'dbo.Orders', N'U') IS NOT NULL
   OR OBJECT_ID(N'dbo.Deliveries', N'U') IS NOT NULL
    THROW 50001, N'Таблицы проекта уже существуют. Данные не изменены.', 1;

SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
-- Таблица клиентов
CREATE TABLE dbo.Clients (
    ClientID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Email NVARCHAR(100)
);

-- Таблица водителей (добавлен телефон)
CREATE TABLE dbo.Drivers (
    DriverID INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    LicenseNumber NVARCHAR(20) UNIQUE,
    Phone NVARCHAR(20)
);

-- Таблица транспорта
CREATE TABLE dbo.Vehicles (
    VehicleID INT PRIMARY KEY IDENTITY(1,1),
    PlateNumber NVARCHAR(10) UNIQUE,
    Model NVARCHAR(50),
    CapacityKg DECIMAL(10,2)
);

-- Таблица заказов (добавлен DriverID)
CREATE TABLE dbo.Orders (
    OrderID INT PRIMARY KEY IDENTITY(1,1),
    ClientID INT FOREIGN KEY REFERENCES dbo.Clients(ClientID) ON DELETE CASCADE,
    DriverID INT FOREIGN KEY REFERENCES dbo.Drivers(DriverID) ON DELETE SET NULL,
    CargoDescription NVARCHAR(255),
    WeightKg DECIMAL(10,2),
    PickupAddress NVARCHAR(200),
    DeliveryAddress NVARCHAR(200),
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Таблица доставок
CREATE TABLE dbo.Deliveries (
    DeliveryID INT PRIMARY KEY IDENTITY(1,1),
    OrderID INT FOREIGN KEY REFERENCES dbo.Orders(OrderID) ON DELETE CASCADE,
    DriverID INT FOREIGN KEY REFERENCES dbo.Drivers(DriverID),
    VehicleID INT FOREIGN KEY REFERENCES dbo.Vehicles(VehicleID),
    Status NVARCHAR(20) CHECK (Status IN ('Planned','InProgress','Completed','Cancelled')),
    StartDate DATETIME,
    EndDate DATETIME
);

-- Индексы для производительности
CREATE INDEX IX_Orders_ClientID ON dbo.Orders(ClientID);
CREATE INDEX IX_Orders_DriverID ON dbo.Orders(DriverID);
CREATE INDEX IX_Deliveries_OrderID ON dbo.Deliveries(OrderID);
CREATE INDEX IX_Deliveries_DriverID ON dbo.Deliveries(DriverID);
CREATE INDEX IX_Deliveries_VehicleID ON dbo.Deliveries(VehicleID);

-- Тестовые данные
INSERT INTO dbo.Clients (Name, Phone, Email) VALUES 
(N'Демо-клиент 1', '+7(111)111-11-11', 'client1@example.invalid'),
(N'Демо-клиент 2', '+7(222)222-22-22', 'client2@example.invalid');

INSERT INTO dbo.Drivers (FullName, LicenseNumber, Phone) VALUES 
(N'Демо-водитель 1', 'AB123456', '+7(111)111-11-22'),
(N'Демо-водитель 2', 'CD789012', '+7(222)222-22-33');

INSERT INTO dbo.Vehicles (PlateNumber, Model, CapacityKg) VALUES 
(N'А001ВВ199', N'ГАЗель NEXT', 1500),
(N'В777АА77', 'MAN TGA', 8000);

INSERT INTO dbo.Orders (ClientID, DriverID, CargoDescription, WeightKg, PickupAddress, DeliveryAddress) VALUES 
(1, 1, N'Кирпич строительный', 1200, N'Демо-адрес погрузки 1', N'Демо-адрес доставки 1'),
(2, 2, N'Офисная мебель', 500, N'Демо-адрес погрузки 2', N'Демо-адрес доставки 2');

INSERT INTO dbo.Deliveries (OrderID, DriverID, VehicleID, Status, StartDate) VALUES 
(1, 1, 1, 'InProgress', '2025-05-10T09:00:00'),
(2, 2, 2, 'Planned', '2025-05-15T10:00:00');
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

-- Проверка
SELECT * FROM dbo.Clients;
SELECT * FROM dbo.Drivers;
SELECT * FROM dbo.Vehicles;
SELECT * FROM dbo.Orders;
SELECT * FROM dbo.Deliveries;
GO
