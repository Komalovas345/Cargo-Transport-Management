# Cargo Transport Management

Учебное десктопное приложение для учёта грузоперевозок, разработанное в рамках дисциплины «Базы данных».

## Возможности

- Просмотр, добавление, изменение и удаление заказов.
- Добавление и редактирование клиентов и водителей.
- Назначение водителей на заказы и выбор ранее использованных адресов.
- Хранение данных в реляционной базе SQL Server.

## Технологии

C#, Windows Forms, .NET Framework 4.7.2, ADO.NET (System.Data.SqlClient), Microsoft SQL Server, T-SQL.

База содержит пять связанных таблиц: Clients, Drivers, Vehicles, Orders и Deliveries. Таблицы транспорта и доставок предусмотрены в схеме; отдельные формы управления ими не реализованы.

## Запуск

1. Установите SQL Server, SQL Server Management Studio (SSMS) и Visual Studio с компонентом «Разработка классических приложений .NET» и пакетом разработчика .NET Framework 4.7.2.
2. Выполните `CreateDatabase.sql` в SSMS. Скрипт создаёт базу CargoTransport и демонстрационные записи. Уже существующие таблицы не удаляются; повторный запуск с такими таблицами останавливает инициализацию.
3. Откройте `CargoTransportApp1/CargoTransportApp1.slnx` в версии Visual Studio с поддержкой SLNX. При необходимости можно открыть непосредственно `CargoTransportApp1/CargoTransportApp1/CargoTransportApp1.csproj`.
4. В `Form1.cs` укажите имя своего SQL Server в переменной `connectionString` (по умолчанию localhost, проверка подлинности Windows). Например, для SQL Server Express: `Server=localhost\SQLEXPRESS;Database=CargoTransport;Trusted_Connection=True;`.
5. Запустите проект клавишей F5.

## Структура

- `CreateDatabase.sql` — создание таблиц, связей, индексов и демонстрационных данных.
- `CargoTransportApp1/` — решение Visual Studio и исходный код приложения.

Демонстрационные записи не предназначены для реальных перевозок. Публикуемая версия проверена статически; сборка и работа с SQL Server требуют проверки в Windows.
