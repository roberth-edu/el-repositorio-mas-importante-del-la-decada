create database maisoon_du_cafe
go
use maisoon_du_cafe
go

--------------------------------------------definimos roles y sus campos------------------------------------
create table roles
(
idRol INT PRIMARY KEY identity(1,1),
nombreRol varchar(100) not null
)

create table usuarios
(
idUsuario INT PRIMARY KEY identity(1,1),
nombreUsuario varchar(100),
telefono int,
email varchar(100),
salario decimal(7,2),
idRol int,
constraint fkRol foreign key (idRol) references roles(idRol) on delete cascade,
)

create table Accesos_sistema
(
idAccesos INT PRIMARY KEY identity(1,1),
nombreAcceso VARCHAR(50) ,
contraseña VARCHAR(255) not null,
fechaCreacion date,
idUsuario int,
constraint fkUsuario01 foreign key (idUsuario) references usuarios(idUsuario) on delete cascade
)

select usuarios.nombreUsuario, telefono, email, contraseña, fechaCreacion from Accesos_sistema
inner join 
usuarios on usuarios.idUsuario = Accesos_sistema.idUsuario

-------------------------------------el almacen (ayuda me costo mucho)----------------------------------------------------
create table categoria_productos (
idCategoria int identity(1,1) primary key,
nombreCategoria varchar(100) not null,
descripcionCategotria varchar(255)
);
select *from categoria_productos


create table precioUnitarios
(
idPrecioUnitario int identity(1,1) primary key,
precioUnitario decimal(10,2) not null check (precioUnitario > 0),
)

create table costoUnitarios
(
idCostoUnitario int identity(1,1) primary key,
costoUnitario decimal(10,2) not null,
)

create table productos (
idProducto int identity(1,1) primary key,
nombreProducto varchar(100) not null,
descripcionProducto varchar(255),
idCategoria int,
idPrecioUnitario int,
idCostoUnitario int,
constraint fkcategoria FOREIGN KEY (idCategoria) REFERENCES categoria_productos(idCategoria)on delete cascade,
constraint fkPrecioUnitario foreign key (idPrecioUnitario) references precioUnitarios(idPrecioUnitario) on delete cascade,
constraint fkcostoUnitario foreign key (idCostoUnitario) references costoUnitarios(idCostoUnitario) on delete cascade
);


create table inventarios (
idInventario int identity(1,1) primary key,
cantidadInventario int not null default 0 check (cantidadInventario >= 0),
puntoReorden int,
ultimaActualizacion date,
idProducto int,
constraint fkProducto foreign key (idProducto) references productos(idProducto) on delete cascade
);

------------------------------------------menuuuuu---------------------------------------------------------------
create table itemMenu_precios (
idPrecio int identity(1,1) primary key,
precioMenu decimal(10,2) not null check (precioMenu > 0),
fechaInicio date not null,
fechaFin date,
);

create table itemMenuDescripciones
(
idItemMenuDescripcion int identity(1,1) primary key,
cantidadMenu int not null default 0 check (cantidadMenu<=0),
instrucciones varchar(100),
)

create table  itemMenus (
idItemMenu int identity(1,1) primary key,
nombreMenu varchar(100) not null,
tiempoPreparacion time,
idCategoria int,
idPrecio int,
idItemMenuDescripcion int,
constraint fkMenuDescripcion foreign key (idItemMenuDescripcion) references itemMenuDescripciones(idItemMenuDescripcion) on delete cascade,
constraint fkPrecios foreign key (idPrecio) references itemMenu_precios(idPrecio) on delete cascade,
constraint fkCategoria2 foreign key (idCategoria) references categoria_productos(idCategoria) on delete cascade
);
select nombreMenu, precioMenu, fechaInicio from itemMenus
inner join
itemMenu_precios on itemMenu_precios.idPrecio = itemMenus.idItemMenu


select *from categoria
------------------------------------------ventas se relacionan con empleado----------------------------------------------------------
create table ventas
(
idVenta int identity(1,1) primary key,
totalVenta float not null check(totalVenta>0),
fechaVenta date not null,
estadoVenta varchar(100),
idUsuario int,
constraint fkUsuarios foreign key (idUsuario) references usuarios(idUsuario) on delete cascade
)

create table detalleVentas
(
idDetalleVenta int identity(1,1) primary key,
productoVenta varchar(100),
cantidadVenta int not null check (cantidadVenta > 0),
subtotal float not null,
id_venta int,
id_item int,
constraint fkVenta foreign key (id_venta) references Ventas(idVenta) on delete cascade,
constraint fkItem foreign key (id_item) references ItemMenus(idItemMenu) on delete cascade
)
SELECT productoVenta, cantidadVenta FROM detalleVentas

insert into detalleVentas (productoVenta, cantidadVenta, subtotal) values 
('mocacchino',15,1.10),
('cafe con leche',11,1)
--------------------------------------------gastos-------------------------------------------------------
create table Gastos (
idGasto int identity(1,1) primary key,
importeGastos decimal(10,2) not null check (importeGastos > 0),
descripcionGasto varchar(255) not null,
fechaGastos date,
idCategoriaGasto int,
idUsuario int,
constraint fkUsuarios01 foreign key (idUsuario) references Usuarios(idUsuario) on delete cascade
);

create table RegistroDiarios (
idRegistro int identity(1,1) primary key,
fecha date not null,
totalVentas decimal(12,2) not null default 0,
totalClientes int not null default 0,
);