-- lab3: база для лабораторной № 3 (WPF + EF Core)
-- Запуск: sqlcmd -S .\SQLEXPRESS -E -b -f 65001 -i database.sql
-- Выполняйте весь файл: :ON ERROR EXIT останавливает скрипт и в SSMS (режим SQLCMD).
:ON ERROR EXIT
-- Сервер: .\SQLEXPRESS, база: lab3
-- Важно: флаг -f 65001 (UTF-8) и N'...' для кириллицы, иначе будут кракозябры.

IF DB_ID('lab3') IS NOT NULL
    THROW 50001, N'База lab3 уже существует. Скрипт остановлен: данные не изменены. Используйте отдельную новую учебную БД.', 1;
GO
CREATE DATABASE lab3;
GO
USE lab3;
GO

-- Таблицы новой учебной базы; существующие данные не удаляются.

CREATE TABLE People (
    IDPeople INT IDENTITY(1,1) PRIMARY KEY,
    Family   NVARCHAR(50) NOT NULL,
    Name     NVARCHAR(50) NOT NULL,
    SecName  NVARCHAR(50) NULL,
    Birthday DATE NULL,
    Sex      BIT NOT NULL DEFAULT 0,
    -- Задание 2 (значение по умолчанию): новые сотрудники = "Сотрудник организации"
    Notes    NVARCHAR(200) NOT NULL DEFAULT N'Сотрудник организации'
);

CREATE TABLE TypeTel (
    IDType  INT IDENTITY(1,1) PRIMARY KEY,
    TypeTel NVARCHAR(50) NOT NULL
);

CREATE TABLE Tel (
    IDTel        INT IDENTITY(1,1) PRIMARY KEY,
    IDPeople     INT NOT NULL REFERENCES People(IDPeople),
    Number       NVARCHAR(20) NOT NULL DEFAULT '000',
    IDType       INT NOT NULL REFERENCES TypeTel(IDType),
    AbonentPlata DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (AbonentPlata >= 0),
    Stoimost_Min DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (Stoimost_Min >= 0)
);

CREATE TABLE Oplata (
    IDOplata   INT IDENTITY(1,1) PRIMARY KEY,
    IDTel      INT NOT NULL REFERENCES Tel(IDTel),
    Date_Start DATE NULL,
    Date_End   DATE NULL,
    Kol_Min    INT NOT NULL DEFAULT 0 CHECK (Kol_Min >= 0),
    CHECK (Date_Start IS NULL OR Date_End IS NULL OR Date_End >= Date_Start)
);
GO

-- Тестовые данные
INSERT INTO TypeTel (TypeTel) VALUES (N'Мобильный'), (N'Домашний'), (N'Рабочий');

INSERT INTO People (Family, Name, SecName, Birthday, Sex, Notes) VALUES
(N'Иванов', N'Иван', N'Иванович', '1990-05-12', 1, N'Сотрудник организации'),
(N'Петрова', N'Анна', N'Сергеевна', '1995-11-03', 0, N'Сотрудник организации');

INSERT INTO Tel (IDPeople, Number, IDType, AbonentPlata, Stoimost_Min) VALUES
(1, '111-11-11', 1, 100.00, 2.50),
(1, '222-22-22', 2, 50.00, 1.00),
(2, '333-33-33', 1, 120.00, 3.00);

INSERT INTO Oplata (IDTel, Date_Start, Date_End, Kol_Min) VALUES
(1, '2024-01-01', '2024-01-31', 60),
(2, '2024-01-01', '2024-01-31', 30),
(3, '2024-01-01', '2024-01-31', 100);
GO

-- Представление для подстановочного поля (Задание 3):
-- вместо IDType показываем название типа TypeName
IF OBJECT_ID('View_Tel_Details', 'V') IS NOT NULL DROP VIEW View_Tel_Details;
GO
CREATE VIEW View_Tel_Details AS
SELECT
    t.IDTel, t.IDPeople, t.Number, t.IDType,
    tt.TypeTel AS TypeName,
    t.AbonentPlata, t.Stoimost_Min
FROM Tel t
JOIN TypeTel tt ON tt.IDType = t.IDType;
GO

-- Представление для окна "Сведения об оплате" (Задание 4):
-- вычисляемое поле Total считается в C# (см. Model/OplataFull.cs),
-- здесь только исходные данные для формулы: AbonentPlata + Stoimost_Min * Kol_Min
IF OBJECT_ID('View_Oplata_Full', 'V') IS NOT NULL DROP VIEW View_Oplata_Full;
GO
CREATE VIEW View_Oplata_Full AS
SELECT
    o.IDOplata, t.IDTel,
    p.Family, p.Name, p.SecName,
    t.Number,
    tt.TypeTel AS TypeName,
    t.AbonentPlata, t.Stoimost_Min,
    o.Date_Start, o.Date_End, o.Kol_Min
FROM Oplata o
JOIN Tel t ON t.IDTel = o.IDTel
JOIN People p ON p.IDPeople = t.IDPeople
JOIN TypeTel tt ON tt.IDType = t.IDType;
GO
