CREATE DATABASE IF NOT EXISTS mechanic_shop_final;
USE mechanic_shop_final;

CREATE TABLE IF NOT EXISTS Customers (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Phone VARCHAR(20) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    INDEX IX_Customers_Name (Name)
);

CREATE TABLE IF NOT EXISTS Vehicles (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Plate VARCHAR(20) NOT NULL,
    Brand VARCHAR(50) NOT NULL,
    Model VARCHAR(50) NOT NULL,
    Year INT NOT NULL,
    CustomerId INT NOT NULL,
    UNIQUE INDEX IX_Vehicles_Plate (Plate),
    CONSTRAINT FK_Vehicles_Customers FOREIGN KEY (CustomerId) REFERENCES Customers (Id) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS Appointments (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    CustomerId INT NOT NULL,
    VehicleId INT NOT NULL,
    AppointmentDate DATETIME(6) NOT NULL,
    Service VARCHAR(100) NOT NULL,
    INDEX IX_Appointments_AppointmentDate (AppointmentDate),
    CONSTRAINT FK_Appointments_Customers FOREIGN KEY (CustomerId) REFERENCES Customers (Id) ON DELETE RESTRICT,
    CONSTRAINT FK_Appointments_Vehicles FOREIGN KEY (VehicleId) REFERENCES Vehicles (Id) ON DELETE RESTRICT
);

INSERT INTO Customers (Name, Phone, Email) VALUES
('Juan Perez', '809-555-1111', 'juan.perez@mail.com'),
('Maria Lopez', '829-555-2222', ''),
('Carlos Santana', '849-555-3333', 'carlos@mail.com');

INSERT INTO Vehicles (Plate, Brand, Model, Year, CustomerId) VALUES
('A123456', 'Toyota', 'Corolla', 2018, 1),
('G987654', 'Honda', 'Civic', 2020, 2),
('L456789', 'Hyundai', 'Tucson', 2022, 3);

INSERT INTO Appointments (CustomerId, VehicleId, AppointmentDate, Service) VALUES
(1, 1, '2026-12-15 09:00:00', 'Oil change'),
(2, 2, '2026-12-15 10:30:00', 'Brake check'),
(3, 3, '2026-12-16 14:00:00', 'Engine diagnosis');
