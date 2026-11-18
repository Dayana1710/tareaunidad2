using System;
using System.Collections.Generic;

DROP DATABASE IF EXISTS Tienda_Maquillaje;
CREATE DATABASE Tienda_Maquillaje;
USE Tienda_Maquillaje;

CREATE TABLE Categoria (
    Codigo INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL
);

CREATE TABLE Producto (
    Codigo INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Cantidad INT NOT NULL,
    CodigoCategoria INT,
    FOREIGN KEY (CodigoCategoria) REFERENCES Categoria(Codigo)
);

INSERT INTO Categoria(Nombre) VALUES ('Rostro');
INSERT INTO Categoria(Nombre) VALUES ('Labios');

INSERT INTO Producto(Nombre, Precio, Cantidad, CodigoCategoria) VALUES ('Base Líquida Mate', 10500, 15, 1);
INSERT INTO Producto(Nombre, Precio, Cantidad, CodigoCategoria) VALUES ('Polvo Compacto', 5000, 20, 1);
INSERT INTO Producto(Nombre, Precio, Cantidad, CodigoCategoria) VALUES ('Labial Mate Mágico', 4000, 30, 2);

SET SQL_SAFE_UPDATES = 0;

DELETE FROM Producto WHERE Nombre = 'Polvo Compacto';

SET SQL_SAFE_UPDATES = 1;