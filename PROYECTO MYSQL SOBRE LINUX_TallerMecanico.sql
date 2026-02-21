CREATE DATABASE IF NOT EXISTS TallerMecanico;
USE TallerMecanico;

-- CLIENTES
CREATE TABLE Clientes (
    clave_interna VARCHAR(20) PRIMARY KEY,
    rfc VARCHAR(13) NOT NULL UNIQUE,
    nombre VARCHAR(50) NOT NULL,
    apellido_paterno VARCHAR(50) NOT NULL,
    apellido_materno VARCHAR(50),
    telefono1 VARCHAR(15) NOT NULL,
    telefono2 VARCHAR(15),
    telefono3 VARCHAR(15),
    calle VARCHAR(100) NOT NULL,
    numero VARCHAR(10) NOT NULL,
    colonia VARCHAR(50) NOT NULL,
    codigo_postal VARCHAR(5) NOT NULL,
    ciudad VARCHAR(50) NOT NULL,
    email VARCHAR(100) UNIQUE,
    fecha_registro DATE NOT NULL DEFAULT (CURRENT_DATE)
);

INSERT INTO Clientes VALUES
('CLI001','GOMJ800101HDF','Juan','González','Martínez','5551234567',NULL,NULL,'Reforma','123','Centro','06000','CDMX','juan@mail.com','2023-01-01'),
('CLI002','LOPA850512MDF','Ana','López','Pérez','5559876543','5552345678',NULL,'Roble','45','Del Valle','03100','CDMX','ana@mail.com','2023-02-01'),
('CLI003','MART900101HDF','Carlos','Martínez','Sánchez','5558765432',NULL,NULL,'Insurgentes','789','Roma','06700','CDMX','carlos@mail.com','2023-03-01'),
('CLI004','SALG920202MDF','María','Salgado','García','5553456789','5554567890','5555678901','Durango','234','Condesa','06100','CDMX','maria@mail.com','2023-04-01'),
('CLI005','HERJ880303HDF','José','Hernández','Jiménez','5556781234',NULL,NULL,'Universidad','567','Narvarte','03020','CDMX','jose@mail.com','2023-05-01');

-- VEHICULOS
CREATE TABLE Vehiculos (
    numero_serie VARCHAR(50) PRIMARY KEY,
    placas VARCHAR(15) NOT NULL UNIQUE,
    marca VARCHAR(50) NOT NULL,
    modelo VARCHAR(50) NOT NULL,
    anio INT NOT NULL,
    color VARCHAR(30) NOT NULL,
    kilometraje INT NOT NULL,
    tipo VARCHAR(30) NOT NULL,
    clave_interna VARCHAR(20) NOT NULL,
    antiguedad INT NOT NULL,
    FOREIGN KEY (clave_interna) REFERENCES Clientes(clave_interna)
);

INSERT INTO Vehiculos VALUES
('SER001','ABC123','Honda','Civic',2018,'Gris',45000,'Sedán','CLI001',YEAR(CURDATE())-2018),
('SER002','DEF456','Chevrolet','Camaro',2019,'Amarillo',30000,'Coupé','CLI002',YEAR(CURDATE())-2019),
('SER003','GHI789','Volkswagen','Jetta',2020,'Blanco',25000,'Sedán','CLI003',YEAR(CURDATE())-2020),
('SER004','JKL012','Subaru','Forester',2017,'Verde',60000,'SUV','CLI004',YEAR(CURDATE())-2017),
('SER005','MNO345','Nissan','Frontier',2021,'Rojo',15000,'Pickup','CLI005',YEAR(CURDATE())-2021);

-- MECANICOS
CREATE TABLE Mecanicos (
    num_empleado INT AUTO_INCREMENT PRIMARY KEY,
    rfc VARCHAR(13) NOT NULL UNIQUE,
    nombre VARCHAR(50) NOT NULL,
    apellido_paterno VARCHAR(50) NOT NULL,
    apellido_materno VARCHAR(50),
    especialidades VARCHAR(200) NOT NULL,
    telefono VARCHAR(15) NOT NULL,
    salario DECIMAL(10,2) NOT NULL,
    anios_experiencia INT NOT NULL
);

INSERT INTO Mecanicos (rfc,nombre,apellido_paterno,apellido_materno,especialidades,telefono,salario,anios_experiencia) VALUES
('RAMJ800101','Javier','Ramírez','López','Motor, Transmisión','5551112233',15000,8),
('GONA850202','Ana','González','Mora','Frenos, Suspensión','5552223344',14000,6),
('PERE900303','Luis','Pérez','Castro','Electricidad, Diagnóstico','5553334455',16000,10),
('DIAZ950404','Mario','Díaz','Ruiz','Aire acondicionado','5554445566',13000,4),
('TORR880505','Laura','Torres','Vega','Hojalatería, Pintura','5555556677',15500,7);

-- SERVICIOS 
CREATE TABLE Servicios (
    clave_servicio INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    descripcion VARCHAR(500),
    costo_base DECIMAL(10,2) NOT NULL,
    tiempo_estimado DECIMAL(4,2) NOT NULL,
    activo BOOLEAN NOT NULL DEFAULT TRUE
);

INSERT INTO Servicios (nombre,descripcion,costo_base,tiempo_estimado) VALUES
('Cambio de aceite','Cambio aceite y filtro',500,1.0),
('Alineación','Alineación y balanceo',800,1.5),
('Frenos','Revisión frenos',400,1.0),
('Diagnóstico','Escaneo electrónico',600,0.5),
('Cambio bujías','Sustitución bujías',700,1.5);

-- REFACCIONES 
CREATE TABLE Refacciones (
    codigo_refaccion INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    marca VARCHAR(50) NOT NULL,
    precio_unitario DECIMAL(10,2) NOT NULL,
    stock_actual INT NOT NULL,
    stock_minimo INT NOT NULL,
    proveedor VARCHAR(100) NOT NULL,
    activo BOOLEAN NOT NULL DEFAULT TRUE
);

INSERT INTO Refacciones (nombre,marca,precio_unitario,stock_actual,stock_minimo,proveedor) VALUES
('Filtro aceite','Fram',80,50,10,'Autopartes SA'),
('Aceite 5W30','Mobil',120,200,30,'Lubricantes MX'),
('Pastillas freno','Bosch',450,30,5,'Frenos MX'),
('Bujías','NGK',350,25,5,'Autopartes SA'),
('Batería','LTH',1200,15,3,'Acumuladores'),
('Filtro aire','Bosch',150,40,8,'Autopartes SA'),
('Amortiguador','Monroe',850,12,2,'Suspensiones'),
('Rótula','Moog',320,18,4,'Suspensiones'),
('Correa','Gates',580,10,2,'Refacciones U'),
('Bomba agua','ACDelco',780,8,1,'Refacciones U'),
('Alternador','Bosch',2500,5,1,'Electropartes'),
('Foco','Philips',200,30,5,'Iluminación'),
('Liquido frenos','Castrol',90,60,10,'Lubricantes MX'),
('Anticongelante','Prestone',220,40,8,'Lubricantes MX'),
('Filtro combustible','Bosch',180,25,5,'Autopartes SA');

-- ORDENES DE SERVICIO
CREATE TABLE Ordenes_Servicio (
    folio_orden INT AUTO_INCREMENT PRIMARY KEY,
    numero_serie VARCHAR(50) NOT NULL,
    fecha_ingreso DATE NOT NULL,
    fecha_estimada_entrega DATE NOT NULL,
    fecha_real_entrega DATE,
    estado VARCHAR(20) NOT NULL,
    costo_total DECIMAL(10,2),
    activo BOOLEAN NOT NULL DEFAULT TRUE,
    FOREIGN KEY (numero_serie) REFERENCES Vehiculos(numero_serie)
);

INSERT INTO Ordenes_Servicio 
(numero_serie,fecha_ingreso,fecha_estimada_entrega,fecha_real_entrega,estado,costo_total)
VALUES
('SER001','2024-02-01','2024-02-02','2024-02-02','Finalizada',1020),
('SER002','2024-02-05','2024-02-06','2024-02-06','Finalizada',1300),
('SER003','2024-02-10','2024-02-12','2024-02-12','Finalizada',750),
('SER004','2024-02-15','2024-02-16',NULL,'En proceso',NULL),
('SER005','2024-02-18','2024-02-20',NULL,'Abierta',NULL);

-- TABLAS INTERMEDIAS
CREATE TABLE Orden_Servicio_Mecanicos (
    folio_orden INT,
    num_empleado INT,
    PRIMARY KEY (folio_orden,num_empleado),
    FOREIGN KEY (folio_orden) REFERENCES Ordenes_Servicio(folio_orden),
    FOREIGN KEY (num_empleado) REFERENCES Mecanicos(num_empleado)
);

INSERT INTO Orden_Servicio_Mecanicos VALUES
(1,1),(1,3),
(2,2),(2,4),
(3,1),(3,5),
(4,3),(5,4);

CREATE TABLE Orden_Servicio_Servicios (
    folio_orden INT,
    clave_servicio INT,
    cantidad INT,
    precio_aplicado DECIMAL(10,2),
    PRIMARY KEY (folio_orden,clave_servicio),
    FOREIGN KEY (folio_orden) REFERENCES Ordenes_Servicio(folio_orden),
    FOREIGN KEY (clave_servicio) REFERENCES Servicios(clave_servicio)
);

INSERT INTO Orden_Servicio_Servicios VALUES
(1,1,1,500),(1,2,1,800),
(2,3,1,400),(2,4,1,600),
(3,1,1,500),(4,4,1,600),(5,2,1,800);

CREATE TABLE Orden_Servicio_Refacciones (
    folio_orden INT,
    codigo_refaccion INT,
    cantidad INT,
    precio_unitario_aplicado DECIMAL(10,2),
    PRIMARY KEY (folio_orden,codigo_refaccion),
    FOREIGN KEY (folio_orden) REFERENCES Ordenes_Servicio(folio_orden),
    FOREIGN KEY (codigo_refaccion) REFERENCES Refacciones(codigo_refaccion)
);

INSERT INTO Orden_Servicio_Refacciones VALUES
(1,1,1,80),(1,2,4,120),
(2,3,1,450),(2,4,1,350),
(3,6,1,150),(4,7,2,850),(5,9,1,580);