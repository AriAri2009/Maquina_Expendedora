--Creación de la base de datos :)--
CREATE DATABASE ProductosMaquina;
USE ProductosMaquina;

--Creación de la tabla Productos :)---
CREATE TABLE Productos(
Codigo nvarchar (100) primary key not null,
Producto nvarchar (200) not null,
Precio decimal not null,
Cantidad int not null, 
);

--Ingresar Datos --
INSERT INTO Productos (Codigo, Producto, Precio, Cantidad) VALUES ('L01', 'Lays Verde', 50.00, 10);
INSERT INTO Productos (Codigo, Producto, Precio, Cantidad) VALUES('L02', 'Lays de Queso', 55.00, 10);
INSERT INTO Productos (Codigo, Producto, Precio, Cantidad) VALUES('D01', 'Salami Chips', 45.00, 10);
INSERT INTO Productos (Codigo, Producto, Precio, Cantidad) VALUES('C01', 'Cheetos Crunchy', 40.00, 10);
INSERT INTO Productos (Codigo, Producto, Precio, Cantidad) VALUES('R01', 'Ruffles Original', 50.00, 10);
INSERT INTO Productos (Codigo, Producto, Precio, Cantidad) VALUES('F01', 'Fritos Original', 35.00, 10);
INSERT INTO Productos (Codigo, Producto, Precio, Cantidad) VALUES('B01', 'Coca-Cola 500ml', 35.00, 10);
INSERT INTO Productos (Codigo, Producto, Precio, Cantidad) VALUES('B02', '7-Up 500ml', 30.00, 10);
INSERT INTO Productos (Codigo, Producto, Precio, Cantidad) VALUES('B03', 'Agua Cristal', 25.00, 10);
INSERT INTO Productos (Codigo, Producto, Precio, Cantidad) VALUES('J01', 'Jugo Rica Naranja', 40.00, 10);
INSERT INTO Productos (Codigo, Producto, Precio, Cantidad) VALUES('J02', 'Jugo Rica Frutpunch', 40.00, 10);
INSERT INTO Productos (Codigo, Producto, Precio, Cantidad) VALUES('L03', 'Yogurt Yopli Fresa', 45.00, 10);

--Actualizando el codigo de los productos----
UPDATE Productos
SET Codigo = 1
WHERE Producto = 'Lays Verde';

UPDATE Productos
SET Codigo = 2
WHERE Producto = 'Lays de Queso';

UPDATE Productos
SET Codigo = 3
WHERE Producto = 'Salami Chips';

UPDATE Productos
SET Codigo = 4
WHERE Producto = 'Cheetos Crunchy';

UPDATE Productos
SET Codigo = 5
WHERE Producto = 'Ruffles Original';

UPDATE Productos
SET Codigo = 6
WHERE Producto = 'Fritos Original';

UPDATE Productos
SET Codigo = 7
WHERE Producto = 'Coca-Cola 500ml';

UPDATE Productos
SET Codigo = 8
WHERE Producto = '7-Up 500ml';

UPDATE Productos
SET Codigo = 9
WHERE Producto = 'Agua Cristal';

UPDATE Productos
SET Codigo = 10
WHERE Producto = 'Jugo Rica Naranja';

UPDATE Productos
SET Codigo = 11
WHERE Producto = 'Jugo Rica Frutpunch';

UPDATE Productos
SET Codigo = 12
WHERE Producto = 'Yogurt Yopli Fresa';

